using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

    class PesananTransportasi
{
    private string namaPenumpang;
    private int idPesanan;
    private string lokasiTujuan;

    private PesananTransportasi(string namaPenumpang, int idPesanan, string lokasiTujuan);
     {  this.namaPenumpang = namaPenumpang;
        this.idPesanan = idPesanan;
        this.lokasiTujuan = lokasiTujuan;
    }
        public string NamaPenumpang { get { return namaPenumpang; } }

    public void tampilInfo {  get; set; }
Console.WriteLine("Nama Penumpang: " + namaPenumpang);
Console.WriteLine("ID Pesanan: " + idPesanan);
Console.WriteLine("Lokasi Tujuan: " + lokasiTujuan);
{ }
        
}

LayananMotor : PesananTransportasi
{
    public string tarifPerKm;

    public LayananMotor(string namaPenumpang, int idPesanan, string lokasiTujuan, string tarifPerKm) : base(string namaPenumpang, int idPesanan, string lokasiTujuan);
{ this.namaPenumpang = namapenumpang;
    this.idPesanan = idpesanan;
    this.lokasiTujuan = lokasiTujuan;
    this.tarifPerKm = tarifPerKm;
}
    public void tampilInfo()
    {
    Console.WriteLine("layanan ojek online roda empat");
    Console.WriteLine("Nama Penumpang: " + namaPenumpang);
    Console.WriteLine("ID Pesanan: " + idPesanan);
    Console.WriteLine("Lokasi Tujuan: " + lokasiTujuan);
    Console.WriteLine("Tarif per Km: " + tarifPerKm);
    }

} 

LayananMobil: PesananTransportasi
{
    public string tarifPerKm;
    public int biayaTol;

public LayananMobil(string namaPenumpang, int idPesanan, string lokasiTujuan, string tarifPerKm) : base(string namaPenumpang, int idPesanan, string lokasiTujuan);
{
    this.namaPenumpang = namapenumpang;
    this.idPesanan = idpesanan;
    this.lokasiTujuan = lokasiTujuan;
    this.tarifPerKm = tarifPerKm;
}
  public void tampilInfo() {
    Console.WriteLine("layanan ojek online roda empat");
    Console.WriteLine("Nama Penumpang: " + namaPenumpang);
    Console.WriteLine("ID Pesanan: " + idPesanan);
    Console.WriteLine("Lokasi Tujuan: " + lokasiTujuan);
    Console.WriteLine("Tarif per Km: " + tarifPerKm);
    Console.WriteLine("Biaya Tol: " + biayaTol);
    }
}
