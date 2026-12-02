import { Injectable } from '@angular/core';
import { formatDate } from '@angular/common';
import { AlertifyService } from './alertify.service';
import { AuthService } from './auth.service';
import { YatirimCekimTalepleriDurum } from '../_models/yatirimTalepleri/yatirimCekimTalepleriDurum.Enum';

export type TalepTipi = 'yatirim' | 'cekim';

/**
 * Yatırım / çekim taleplerini, durumuna göre hazır metin formatında panoya kopyalar.
 * Örnek:
 *   ONAYLI YATIRIM 🟢
 *   TALEP NO: ...
 *   TRANSACTION ID: ...
 *   ...
 */
@Injectable({
  providedIn: 'root'
})
export class TalepKopyalaService {

  constructor(private alertify: AlertifyService, private authService: AuthService) { }

  // durum verilmezse kaydın kendi durumu kullanılır (Tüm Yatırımlar / Tüm Çekimler sekmeleri)
  kopyala(item: any, tip: TalepTipi, durum?: YatirimCekimTalepleriDurum) {
    this.copyToClipboard(this.metinOlustur(item, tip, durum));
  }

  metinOlustur(item: any, tip: TalepTipi, durum?: YatirimCekimTalepleriDurum): string {
    const islemAdi = tip === 'yatirim' ? 'YATIRIM' : 'ÇEKİM';
    const isAdmin = this.authService.isAdmin();

    let baslik: string;
    let tarihEtiketi: string;
    let tarih: Date | string | undefined;

    switch (Number(durum ?? item.durum)) {
      case YatirimCekimTalepleriDurum.Onaylandi:
        baslik = `ONAYLI ${islemAdi} 🟢`;
        tarihEtiketi = 'ONAY TARİHİ';
        tarih = item.onayTarihi;
        break;
      case YatirimCekimTalepleriDurum.Red:
        baslik = `İPTAL ${islemAdi} 🔴`;
        tarihEtiketi = 'İPTAL TARİHİ';
        tarih = item.onayTarihi;
        break;
      default:
        baslik = `BEKLEYEN ${islemAdi} 🟡`;
        tarihEtiketi = 'KAYIT TARİHİ';
        tarih = item.kayitTarihi;
        break;
    }

    const lines: string[] = [
      baslik,
      `TALEP NO: ${this.deger(item.talepNoWithFormated)}`,
      `TRANSACTION ID: ${this.deger(item.webSiteTransactionId)}`,
      `KULLANICI ID: ${this.deger(item.userId)}`,
      `KULLANICI ADI: ${this.deger(item.userName)}`,
      `İSİM SOYİSİM: ${this.deger(item.adSoyad)}`
    ];

    // Hesap bilgileri tablolarda sadece admin'e gösteriliyor; kopyalanan metinde de aynı kural geçerli.
    if (isAdmin) {
      if (tip === 'yatirim') {
        lines.push('ALICI HESAP:');
        lines.push(this.deger(item.hesapSahibi));
        lines.push(this.deger(item.hesapNo));
      }
      else {
        lines.push(`ÜYE İBANI: ${this.deger(item.hesapNo)}`);
      }
    }

    lines.push(`TUTAR: ${this.formatTutar(item.tutar)}`);
    lines.push(`${tarihEtiketi}: ${this.formatTarih(tarih)}`);

    return lines.join('\n');
  }

  private deger(value: any): string {
    return value === null || value === undefined ? '' : String(value).trim();
  }

  private formatTutar(tutar: number): string {
    const sayi = Number(tutar) || 0;
    return '₺' + sayi.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }

  private formatTarih(tarih: Date | string | undefined): string {
    if (!tarih) return '';
    try {
      return formatDate(tarih, 'dd/MM/yyyy HH:mm:ss', 'en-US');
    }
    catch {
      return '';
    }
  }

  private copyToClipboard(text: string) {
    if (navigator.clipboard && window.isSecureContext) {
      navigator.clipboard.writeText(text)
        .then(() => this.alertify.success('Kopyalandı'))
        .catch(() => this.copyToClipboardFallback(text));
    }
    else {
      this.copyToClipboardFallback(text);
    }
  }

  // http (güvenli olmayan) ortamlar için yedek yöntem
  private copyToClipboardFallback(text: string) {
    const textArea = document.createElement('textarea');
    textArea.value = text;
    textArea.style.position = 'fixed';
    textArea.style.opacity = '0';
    document.body.appendChild(textArea);
    textArea.select();
    try {
      document.execCommand('copy');
      this.alertify.success('Kopyalandı');
    }
    catch {
      this.alertify.error('Kopyalama başarısız');
    }
    document.body.removeChild(textArea);
  }
}
