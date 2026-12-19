using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Deployment.Application;
using System.Collections;
using System.Net;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using Microsoft.Win32;
using System.Management;
using System.Windows.Forms;
using EpEren.Fivem.ServerStatus.BaseAPI;
namespace ogulcanozenTools
{
    public partial class anasayfa : UserControl
    {
        public anasayfa()
        {

         
       InitializeComponent();
        }

        int TimerVal = 20;
        Fivem Server;
        private void anasayfa_Load(object sender, EventArgs e)
        {

            Server = new Fivem("5ajboa");


            lblTarih.Text = DateTime.Now.ToLongDateString(); // Tarih bilgisi

            for (int i = 0; i < Server.GetVars().Count; i++)
            {
                label1.Text += Server.GetVars()[i].key + " => " + Server.GetVars()[i].value + "\n";
            }

            /***************************************************************************/
            /*********************************SISTEM************************************/

            // Windows Bilgisi
            lblSistem.Text = System.Environment.OSVersion.ToString(); // Windows bilgisi

            // İşlemci bilgisi
            lblİslemciCekirdek.Text = System.Environment.ProcessorCount.ToString();
            RegistryKey Rkey1 = Registry.LocalMachine;
            Rkey1 = Rkey1.OpenSubKey("HARDWAREDESCRIPTIONSystemCentralProcessor");


            /*********************************SISTEM************************************/
            /***************************************************************************/
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
