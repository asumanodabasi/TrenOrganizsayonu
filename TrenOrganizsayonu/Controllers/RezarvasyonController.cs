using Microsoft.AspNetCore.Mvc;
using TrenOrganizsayonu.Models;

namespace TrenOrganizsayonu.Controllers
{
    public class RezarvasyonController : Controller
    {
        [HttpPost]
        public IActionResult MakeReservation([FromBody] RezervasyonIstegi istek)
        {
            var response = new RezervasyonSonuc //rezervasyon yapılamıyorsa 
            {
                YerlesimAyrinti = new List<YerlesimAyrinti>(),
                RezervasyonYapilabilir = false   
            };

            // eger hic yolcu yoksa veya tren bilgisi yoksa hata donmemek için bos yanıt
            if (istek == null || istek.Tren == null || istek.RezervasyonYapilacakKisiSayisi <= 0)
            {
                return Ok(response);
            }

            // kisiler farklı vagonlara yerlestirilebilir
            if (istek.KisilerFarkliVagonlaraYerlestirilebilir)
            {
                int yerlestirilmesiGerekenKisiSayisi = istek.RezervasyonYapilacakKisiSayisi;
                var geciciYerlesimListesi = new List<YerlesimAyrinti>();

                foreach (var vagon in istek.Tren.Vagonlar)
                {
                    // %70 kuralına gore bu vagona en fazla kac kisi binebilir
                    int maxKapasite70 = (int)(vagon.Kapasite * 0.70);
                    int binesiMumkunYolcuSayisi = maxKapasite70 - vagon.DoluKoltukAdet;

                    // eger vagonda yer varsa
                    if (binesiMumkunYolcuSayisi > 0)
                    {
                        // bu vagona, ihtiyacımız olandan fazlasını koyamayız, o yüzden min alıyoruz.
                        int alinacakYolcu = System.Math.Min(yerlestirilmesiGerekenKisiSayisi, binesiMumkunYolcuSayisi);

                        geciciYerlesimListesi.Add(new YerlesimAyrinti
                        {
                            VagonAdi = vagon.Ad,
                            KisiSayisi = alinacakYolcu
                        });

                        yerlestirilmesiGerekenKisiSayisi -= alinacakYolcu;
                    }

                    // tum yolcular yerlestiyse loop cik
                    if (yerlestirilmesiGerekenKisiSayisi == 0)
                        break;
                }

                // dongu bittiginde herkes yerlesebildiyse onayla
                if (yerlestirilmesiGerekenKisiSayisi == 0)
                {
                    response.RezervasyonYapilabilir = true;
                    response.YerlesimAyrinti = geciciYerlesimListesi;
                }
            }
            // Kisiler aynı vagonda ise
            else
            {
                foreach (var vagon in istek.Tren.Vagonlar)
                {
                    // %70 kuralına gore kapasite kontrolu
                    int maxKapasite70 = (int)(vagon.Kapasite * 0.70);
                    int binesiMumkunYolcuSayisi = maxKapasite70 - vagon.DoluKoltukAdet;

                    // bu tek vagon, tum grubu alabiliyor mu?
                    if (binesiMumkunYolcuSayisi >= istek.RezervasyonYapilacakKisiSayisi)
                    {
                        response.RezervasyonYapilabilir = true;
                        response.YerlesimAyrinti.Add(new YerlesimAyrinti
                        {
                            VagonAdi = vagon.Ad,
                            KisiSayisi = istek.RezervasyonYapilacakKisiSayisi
                        });

                        // uygun vagon bulundu, islem tamam.
                        break;
                    }
                }
            }

            return Ok(response);
        }
}
    }