import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Durum } from '../_enums/durum.enum';
import { WebSiteKasaHaraketleriCreateDto } from '../_models/webSiteKasaHaraketleri/webSiteKasaHaraketleriCreate.dto';
import { WebSiteKasaHaraketleriFilter, WebSiteKasaHaraketleriPagingFilter } from '../_models/webSiteKasaHaraketleri/webSiteKasaHaraketleriFilter';
import { WebSiteKasaHaraketleriListDto } from '../_models/webSiteKasaHaraketleri/webSiteKasaHaraketleriList.dto';
import { WebSiteleriListDto } from '../_models/websiteleri/websiteleriList.dto';
import { AlertifyService } from '../_services/alertify.service';
import { WebSiteKasaHaraketleriService } from '../_services/websiteKasaHaraketleri.service';
import { WebSiteleriService } from '../_services/websiteleri.service';
import { Authorization } from '../_constants/authorizations';
import { AuthService } from '../_services/auth.service';
import { RecordsPerPage } from '../_constants/constants';
import { WebSiteKasaHaraketleriVirmanCreateDto } from '../_models/webSiteKasaHaraketleri/webSiteKasaHaraketleriVirmanCreate.dto';
import { WebSiteKasaHaraketleriVirmanService } from '../_services/websiteKasaHaraketleriVirman.service';

declare var $: any;

@Component({
  selector: 'app-kasa-haraketleri-site',
  templateUrl: './kasa-haraketleri-site.component.html',
  styleUrls: ['./kasa-haraketleri-site.component.css']
})
export class KasaHaraketleriSiteComponent implements OnInit {

  Authorization = Authorization;

  @ViewChild('kasaHaraketleriEkleModalButton') kasaHaraketleriEkleModalButton!: ElementRef;
  @ViewChild('kasaHaraketleriEkleModalKapatButton') kasaHaraketleriEkleModalKapatButton!: ElementRef;
  @ViewChild('kasaHaraketleriSilModalKapatButton') kasaHaraketleriSilModalKapatButton!: ElementRef;

  @ViewChild('virmanEkleModalButton') virmanEkleModalButton!: ElementRef;
  @ViewChild('virmanEkleModalKapatButton') virmanEkleModalKapatButton!: ElementRef;


  webSiteleriDronDownModel: WebSiteleriListDto[] = [];

  kasaHaraketleriList: WebSiteKasaHaraketleriListDto[] = [];
  kasaHaraketleriCreateModel!: WebSiteKasaHaraketleriCreateDto;

  kasaHaraketleriVirmanCreateModel!: WebSiteKasaHaraketleriVirmanCreateDto;

  kasaHaraketleriFilter!: WebSiteKasaHaraketleriPagingFilter;

  kasaGirisCikisToplamTitle: string = "Websitelerinden Alınan Toplam Ödeme";
  kasaGirisGirisToplamTitle: string = "Websitelerine Yapılan Toplam Ödeme";


  public isDeleting: boolean = false;
  public isCreating: boolean = false;

  selectedItemId: string = "";

  copiedItemId: string | null = null;
  private copiedTimeout: any;

  activePage: number = 1;
  totalPages: number = 0;

  constructor(
    private authService: AuthService,
    private kasaHaraketleriService: WebSiteKasaHaraketleriService,
    private kasaHaraketleriVirmanService: WebSiteKasaHaraketleriVirmanService,
    private webSiteleriService: WebSiteleriService,
    private alertify: AlertifyService) {

    this.createEmptyModel();
    this.createEmptyVirmanModel();

    this.kasaHaraketleriFilter = {
      webSiteId: this.isWebSiteKullanicisi() ? this.authService.getWebsiteId() : '',
      durum: '',
      islemTipi: '',
      createdDateStart: '',
      createdDateEnd: '',
      pageNumber: 1,
      recordsPerPage: RecordsPerPage
    }

  }

  ngOnInit(): void {

    if (this.isWebSiteKullanicisi()) {
      this.kasaGirisCikisToplamTitle = "Yapılan Ödeme";
      this.kasaGirisGirisToplamTitle = "Alınan Ödeme";
    }

    this.getWebSiteleri();
    this.getAll();
  }

  ngAfterViewInit() {

    $('.dateControl').datepicker({
      language: 'tr',
      keyboardNavigation: false,
      forceParse: false,
      calendarWeeks: true,
      autoclose: true,
      format: "dd/mm/yyyy"
    });

  }

  createEmptyModel() {
    this.kasaHaraketleriCreateModel = {
      id: '00000000-0000-0000-0000-000000000000',
      webSitesiId: this.isWebSiteKullanicisi() ? this.authService.getWebsiteId() : '',
      aciklama: '',
      tutar: 0,
      dovizKuru: 0,
      usdtMiktar: 0,
      usdtAdres: '',
      usdtTxtNo: '',
      resimUrl: '',
      islemTipi: this.isWebSiteKullanicisi() ? 2 : 1,
      durum: 1
    };
  }

  createEmptyVirmanModel() {
    this.kasaHaraketleriVirmanCreateModel = {
      fromWebSitesiId: '00000000-0000-0000-0000-000000000000',
      fromVirmanIslemTipi: 1,
      toWebSitesiId: '00000000-0000-0000-0000-000000000000',
      toVirmanIslemTipi: -1,
      tutar: 0,
      dovizKuru: 0,
      usdtMiktar: 0,
      usdtAdres: '',
      usdtTxtNo: '',
      resimUrl: '',
      aciklama: ''
    };
  }

  filterChanged(createdDateStart: string, createdDateEnd: string) {
    this.kasaHaraketleriFilter.createdDateStart = createdDateStart;
    this.kasaHaraketleriFilter.createdDateEnd = createdDateEnd;

    this.getAll();
  }

  getWebSiteleri() {
    this.webSiteleriService.getSelectList().subscribe((reponse) => {
      this.webSiteleriDronDownModel = reponse.result;
    });
  }

  getAll(pageNumber: number = 1) {

    this.kasaHaraketleriFilter.pageNumber = pageNumber;

    this.kasaHaraketleriService.getAllWithPaging(this.kasaHaraketleriFilter).subscribe((response) => {
      if (response.success) {
        this.kasaHaraketleriList = response.result;
        this.activePage = pageNumber;
        this.totalPages = response.totalPages;
      }
      else {
        this.alertify.error(response.message);
      }

    })
  }

  downloadExcel() {
    this.kasaHaraketleriService.exportToExcel(this.kasaHaraketleriFilter).subscribe((response) => {
      if (response.success) {

        var binaryData = atob(response.result.base64String);

        const blob = new Blob([new Uint8Array(binaryData.length).map((_, index) => binaryData.charCodeAt(index))], {
          type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
        });

        const url = window.URL.createObjectURL(blob);

        const a = document.createElement('a');
        a.href = url;
        a.download = response.result.fileName;
        a.click();

        window.URL.revokeObjectURL(url);

      }
      else {
        this.alertify.error(response.message);
      }

    })
  }

  closeKasaHaraketleriSilModal() {
    if (this.kasaHaraketleriSilModalKapatButton && this.kasaHaraketleriSilModalKapatButton.nativeElement) {
      this.kasaHaraketleriSilModalKapatButton.nativeElement.click();
    }
  }

  cancelDelete() {
    this.selectedItemId = "";
  }

  startDelete(itemId: string) {
    this.selectedItemId = itemId;
  }

  deleteRecord() {
    if (this.selectedItemId !== "") {
      this.isDeleting = true;
      this.kasaHaraketleriService.delete(this.selectedItemId).subscribe({
        next: (response) => {
          this.getAll();

          if (response.success) {
            this.alertify.success(response.message);
          }
          else {
            this.alertify.error(response.message);
          }
        },
        error: error => {
          this.selectedItemId = "";
          this.isDeleting = false;
          this.closeKasaHaraketleriSilModal();
        },
        complete: () => {
          this.selectedItemId = "";
          this.isDeleting = false;
          this.closeKasaHaraketleriSilModal();
        }
      });
    }
  }

  startEdit(itemId: string) {
    this.kasaHaraketleriService.getById(itemId).subscribe({
      next: (response) => {
        if (!response.success) {
          this.alertify.error(response.message);
        }
        else {
          if (this.kasaHaraketleriEkleModalButton && this.kasaHaraketleriEkleModalButton.nativeElement) {
            this.kasaHaraketleriCreateModel = {
              id: response.result.id,
              webSitesiId: response.result.webSitesiId,
              aciklama: response.result.aciklama,
              tutar: response.result.tutar,
              dovizKuru: response.result.dovizKuru,
              usdtMiktar: response.result.usdtMiktar,
              usdtAdres: response.result.usdtAdres,
              usdtTxtNo: response.result.usdtTxtNo,
              resimUrl: response.result.resimUrl,
              islemTipi: response.result.islemTipi,
              durum: response.result.durum
            };

            this.kasaHaraketleriEkleModalButton.nativeElement.click();
          }
        }
      },
      error: error => {
        alert(error);
      },
      complete: () => {
      }
    })
  }


  openVirmanEkleModal() {
    this.createEmptyVirmanModel();
    this.virmanEkleModalButton.nativeElement.click();
  }

  closeVirmanEkleModalKapat() {
    if (this.virmanEkleModalKapatButton && this.virmanEkleModalKapatButton.nativeElement) {
      this.createEmptyVirmanModel();
      this.virmanEkleModalKapatButton.nativeElement.click();
    }
  }

  onFromVirmanIslemTipiChange() {
    this.kasaHaraketleriVirmanCreateModel.toVirmanIslemTipi = this.kasaHaraketleriVirmanCreateModel.fromVirmanIslemTipi == 1 ? -1 : 1;
  }

  onToVirmanIslemTipiChange() {
    this.kasaHaraketleriVirmanCreateModel.fromVirmanIslemTipi = this.kasaHaraketleriVirmanCreateModel.toVirmanIslemTipi == 1 ? -1 : 1;
  }

  closeKasaHaraketleriEkleModal() {
    if (this.kasaHaraketleriEkleModalKapatButton && this.kasaHaraketleriEkleModalKapatButton.nativeElement) {
      this.kasaHaraketleriEkleModalKapatButton.nativeElement.click();
    }
  }

  openKasaHaraketleriEkleModal() {
    this.createEmptyModel();
    this.kasaHaraketleriEkleModalButton.nativeElement.click();
  }

  submitCreateKasaHaraketleriForm(kasaHaraketleriForm: NgForm) {
    if (!kasaHaraketleriForm.valid) {
      this.alertify.error("Zorunlu alanları doldurunuz!");
      return;
    }

    this.kasaHaraketleriCreateModel.durum = Number(this.kasaHaraketleriCreateModel.durum);

    this.isCreating = true;

    if (this.isCreate()) {
      this.kasaHaraketleriService.create(this.kasaHaraketleriCreateModel).subscribe({
        next: response => {
          if (response.success) {
            this.closeKasaHaraketleriEkleModal();
            this.createEmptyModel();
            this.getAll();
            this.alertify.success("Kayıt eklendi");
          }
          else {
            this.alertify.error(response.message);
          }
          this.isCreating = false;
        },
        error: error => {
          this.isCreating = false;
        },
        complete: () => {
        }
      });
    }
    else {
      this.kasaHaraketleriService.update(this.kasaHaraketleriCreateModel).subscribe({
        next: response => {
          if (response.success) {
            this.closeKasaHaraketleriEkleModal();
            this.createEmptyModel();
            this.getAll();
            this.alertify.success("Kayıt güncellendi");
          }
          else {
            this.alertify.error(response.message);
          }
          this.isCreating = false;
        },
        error: error => {
          this.isCreating = false;
        },
        complete: () => {
        }
      });
    }

  }

  closeKasaHaraketleriEkleModalKapat() {
    this.createEmptyModel();
  }


  submitCreateKasaHaraketleriVirmanForm(kasaHaraketleriVirmanForm: NgForm) {
    if (!kasaHaraketleriVirmanForm.valid) {
      this.alertify.error("Zorunlu alanları doldurunuz!");
      return;
    }

    this.isCreating = true;


    this.kasaHaraketleriVirmanService.create(this.kasaHaraketleriVirmanCreateModel).subscribe({
      next: response => {
        if (response.success) {
          this.closeVirmanEkleModalKapat();
          this.getAll();
          this.alertify.success("Kayıt eklendi");
        }
        else {
          this.alertify.error(response.message);
        }
        this.isCreating = false;
      },
      error: error => {
        this.isCreating = false;
      },
      complete: () => {
      }
    });
  }

  private isCreate(): boolean {
    return this.kasaHaraketleriCreateModel.id == "00000000-0000-0000-0000-000000000000";
  }

  copyKasaHaraketiInfo(item: WebSiteKasaHaraketleriListDto) {
    const formatNumber = (value: number) =>
      (value ?? 0).toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    const lines: string[] = [
      `${item.webSiteKisaBaslik ?? ''}`,
      `${formatNumber(item.tutar)} TL/ USDT KASA TESLİMATI`,
      `USDT KUR : ${formatNumber(item.dovizKuru)} TL`,
      `USDT MİKTAR : ${formatNumber(item.usdtMiktar)} USDT`,
      `Gönderilen adres: ${item.usdtAdres ?? ''}`
    ];

    // Komisyon, ana kayda TopId ile bağlı otomatik oluşturulan satırdır
    const komisyonItem = this.kasaHaraketleriList.find(k => k.topId === item.id);
    if (komisyonItem) {
      lines.push(`Teslimat Komisyonu: ${formatNumber(komisyonItem.tutar)} TL`);
    }

    const txtNo = (item.usdtTxtNo ?? '').trim();
    if (txtNo) {
      lines.push(txtNo.startsWith('http') ? txtNo : `https://tronscan.org/#/transaction/${txtNo}`);
    }

    this.copyToClipboard(lines.join('\n\n'), item.id);
  }

  private copyToClipboard(text: string, itemId: string) {
    if (navigator.clipboard && window.isSecureContext) {
      navigator.clipboard.writeText(text)
        .then(() => this.onCopied(itemId))
        .catch(() => this.copyToClipboardFallback(text, itemId));
    }
    else {
      this.copyToClipboardFallback(text, itemId);
    }
  }

  // http (güvenli olmayan) ortamlar için yedek yöntem
  private copyToClipboardFallback(text: string, itemId: string) {
    const textArea = document.createElement('textarea');
    textArea.value = text;
    textArea.style.position = 'fixed';
    textArea.style.opacity = '0';
    document.body.appendChild(textArea);
    textArea.select();
    try {
      document.execCommand('copy');
      this.onCopied(itemId);
    }
    catch {
      this.alertify.error("Kopyalama başarısız");
    }
    document.body.removeChild(textArea);
  }

  // Butonu kısa süreliğine "Kopyalandı" durumuna alır
  private onCopied(itemId: string) {
    this.copiedItemId = itemId;
    this.alertify.success("Bilgiler kopyalandı");

    clearTimeout(this.copiedTimeout);
    this.copiedTimeout = setTimeout(() => this.copiedItemId = null, 1500);
  }

  getDurumText(durum: number) {
    if (durum == Durum.Bekliyor) return "Bekliyor";
    if (durum == Durum.Onaylandi) return "Onaylandı";
    if (durum == Durum.Red) return "Red";

    return "";
  }

  kasaGirisCikisToplam(islemTipi: number | number[]): number {
    const tipiList = Array.isArray(islemTipi) ? islemTipi : [islemTipi];
    if (!tipiList || tipiList.length === 0) {
      return 0;
    }

    return this.kasaHaraketleriList
      .filter(item => tipiList.includes(item.islemTipi))
      .reduce((sum, item) => sum + item.tutar, 0);
  }

  getAraToplam() {
    if (this.isWebSiteKullanicisi()) {
      return this.kasaGirisCikisToplam(2) - this.kasaGirisCikisToplam(1);
    }

    return this.kasaGirisCikisToplam(1) - this.kasaGirisCikisToplam(2);
  }

  isWebSiteKullanicisi() {
    return this.authService.isWebSiteKullanicisi();
  }
}
