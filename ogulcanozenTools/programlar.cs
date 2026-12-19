using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace ogulcanozenTools
{
    public partial class programlar : UserControl
    {
        public programlar()
        {
            InitializeComponent();
        }

        private void btnJava_Click(object sender, EventArgs e) 
        {
            Process.Start("https://javadl.oracle.com/webapps/download/AutoDL?BundleId=242029_3d5a2bb8f8d4428bbe94aed7ec7ae784");
        }

        private void btnFlashPlayer_Click(object sender, EventArgs e)
        {
            Process.Start("https://get.adobe.com/tr/flashplayer/download/?installer=FP_32_for_Opera_and_Chromium_-_PPAPI&os=Windows%2010&browser_type=KHTML&browser_dist=Chrome&dualoffer=false&mdualoffer=true&stype=7625&d=McAfee_Security_Scan_Plus&d=McAfee_Safe_Connect");
            Process.Start("https://get.adobe.com/tr/flashplayer/download/?installer=FP_32_for_Firefox_-_NPAPI&os=Windows%2010&browser_type=KHTML&browser_dist=Chrome&dualoffer=false&mdualoffer=true&stype=7625&d=McAfee_Security_Scan_Plus&d=McAfee_Safe_Connect");

        }

        private void btnAdobeAir_Click(object sender, EventArgs e)
        {
            Process.Start("https://get.adobe.com/air/download/?installer=Adobe_AIR_32.0_for_Win64&stype=7625&standalone=1");
        }

        private void btnNvidiaDriver_Click(object sender, EventArgs e)
        {
            Process.Start("http://tr.download.nvidia.com/Windows/417.35/417.35-desktop-win10-64bit-international-whql-rp.exe");

        }

        private void btnDiscord_Click(object sender, EventArgs e)
        {
            Process.Start("https://discord.com/api/download?platform=win");
        }

        private void btnGit_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/git-for-windows/git/releases/download/v2.27.0.windows.1/Git-2.27.0-64-bit.exe");
        }

        private void btnIntel_Click(object sender, EventArgs e)
        {
            Process.Start("https://downloadmirror.intel.com/29634/eng/chipset-10.1.18383.8213-public-mup.zip");

        }

        private void btnLighshot_Click(object sender, EventArgs e)
        {
            Process.Start("https://app.prntscr.com/build/setup-lightshot.exe");
        }

        private void btnSteam_Click(object sender, EventArgs e)
        {
            Process.Start("https://steamcdn-a.akamaihd.net/client/installer/SteamSetup.exe");
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.computerbase.de/downloads/systemtools/all-in-one-runtimes/");
        }

        private void btnEdge_Click(object sender, EventArgs e)
        {
            Process.Start("https://c2rsetup.officeapps.live.com/c2r/downloadEdge.aspx?ProductreleaseID=Edge&platform=Default&version=Edge&source=EdgeStablePage&Channel=Stable&language=tr");
        }

        private void btnGoogle_Click(object sender, EventArgs e)
        {
            Process.Start("https://dl.google.com/tag/s/appguid%3D%7B8A69D345-D564-463C-AFF1-A69D9E530F96%7D%26iid%3D%7BC15BA842-EBB0-7D49-06E7-A13B2E494C55%7D%26lang%3Dtr%26browser%3D2%26usagestats%3D1%26appname%3DGoogle%2520Chrome%26needsadmin%3Dprefers%26ap%3Dx64-stable-statsdef_1%26installdataindex%3Dempty/update2/installers/ChromeSetup.exe");
        }

        private void btnOffice_Click(object sender, EventArgs e)
        {
            Process.Start("http://indir.gezginler.net/i/17524/31373532345f323032302d30372d3131/x64/");
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/notepad-plus-plus/notepad-plus-plus/releases/download/v7.8.8/npp.7.8.8.Installer.exe");
        }

        private void btnSpotify_Click(object sender, EventArgs e)
        {
            Process.Start("https://download.scdn.co/SpotifySetup.exe");
        }

        private void btnWhatsApp_Click(object sender, EventArgs e)
        {
            Process.Start("https://web.whatsapp.com/desktop/windows/release/x64/WhatsAppSetup.exe");

        }

        private void btnWinRar_Click(object sender, EventArgs e)
        {
            Process.Start("http://indir.gezginler.net/i/1740/313734305f323032302d30372d3131/x64//");
        }

        private void btnSilverlight_Click(object sender, EventArgs e)
        {
            Process.Start("https://download.microsoft.com/download/D/D/F/DDF23DF4-0186-495D-AA35-C93569204409/50918.00/Silverlight_x64.exe");
        }

        private void btnDirectX_Click(object sender, EventArgs e)
        {
            Process.Start("https://download.microsoft.com/download/1/7/1/1718CCC4-6315-4D8E-9543-8E28A4E18C4C/dxwebsetup.exe");
        }
    }
}

