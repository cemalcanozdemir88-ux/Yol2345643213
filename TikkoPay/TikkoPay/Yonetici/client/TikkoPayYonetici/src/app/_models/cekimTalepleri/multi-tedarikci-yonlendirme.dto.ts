export interface MultiTedarikciYonlendirmeDto {
    cekimTalepleriId: string; 
    tedarikciWithAmount: TedarikciWithAmount[];
    ekran?: YonlendirmeEkranBilgisi;
  }
  
  export interface TedarikciWithAmount {
    tedarikciId: string; 
    amount: number;
  }

  // Sadece log için: kullanıcının ekranda ne gördüğü.
  export interface YonlendirmeEkranBilgisi {
    tiklamaNo?: string;
    ekrandaTedarikci?: string;
    ekrandaYonlendirilmeTarihi?: string;
    uyariGosterildi?: boolean;
    uyariAcilis?: string;
    uyariOnay?: string;
    listeYuklenme?: string;
    satirTiklama?: string;
    yonlendirTiklama?: string;
  }
