using Main.Model;
using Main.Utils;
using System.IO;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class CariBarang : Form
    {
        public CariBarang()
        {
            InitializeComponent();
            namaBarangDisplay.ReadOnly = true;
            kodeBarangDisplay.ReadOnly = true;
            stokBarangDisplay.ReadOnly = true;
            hargaBarangDisplay.ReadOnly = true;
        }

        private void cariBTN_Click(object sender, EventArgs e)
        {
            var dataPathCandidates = new[] {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Main", "Data", "dataBarang.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Main", "Data", "dataBarang.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "Main", "Data", "dataBarang.json"),
                Path.Combine("Main", "Data", "dataBarang.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dataBarang.json")
            };

            string dataFile = dataPathCandidates.FirstOrDefault(p => File.Exists(p));
            if (dataFile == null)
            {
                MessageBox.Show("Data file not found: dataBarang.json");
                return;
            }

            List<Barang> list = ReadJSON(dataFile);
            string namabarang = namaBarangInput.Text?.Trim();
            Barang found = cariBarang(list, namabarang);

            if (found != null)
            {
                
                string configPath = Path.Combine(Path.GetDirectoryName(dataFile), "..", "Data", "tableConfig.json");

                configPath = Path.Combine(Path.GetDirectoryName(dataFile), "tableConfig.json");

                TableConfig cfg = TableDriven.LoadConfig(configPath) ?? TableDriven.LoadConfig(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Main", "Data", "tableConfig.json"));

                if (cfg != null)
                {
                    
                    foreach (var f in cfg.fields)
                    {
                        if (string.IsNullOrWhiteSpace(f.property)) continue;
                        var pi = typeof(Barang).GetProperty(f.property, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                        if (pi == null) continue;
                        var val = pi.GetValue(found)?.ToString() ?? string.Empty;

                        
                        switch (f.property.ToLower())
                        {
                            case "namabarang": namaBarangDisplay.Text = val; break;
                            case "kodebarang": kodeBarangDisplay.Text = val; break;
                            case "jumlahbarang": stokBarangDisplay.Text = val; break;
                            case "hargabarang": hargaBarangDisplay.Text = val; break;
                        }
                    }
                }
                else
                {
                    
                    namaBarangDisplay.Text = found.NamaBarang;
                    kodeBarangDisplay.Text = found.KodeBarang.ToString();
                    stokBarangDisplay.Text = found.JumlahBarang.ToString();
                    hargaBarangDisplay.Text = found.HargaBarang.ToString();
                }
            }
            else
            {
                MessageBox.Show("Barang Tidak Ditemukan");
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose(); 

        }
        public List<Barang> ReadJSON(string filePathDataBarang)
        {
            List<Barang> DataBarang = new List<Barang>();
            try
            {
                string configJsonData = File.ReadAllText(filePathDataBarang);
                var opts = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
                DataBarang = JsonSerializer.Deserialize<List<Barang>>(configJsonData, opts) ?? new List<Barang>();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return DataBarang;
        }
        private Barang cariBarang(List<Barang> DataBarang,String namaBarang)
        {
            for(int i = 0; i < DataBarang.Count; i++)
            {
                if (DataBarang[i].NamaBarang.Equals(namaBarang))
                {
                    return DataBarang[i];
                }
            }
            return null;

        }

    }
}
