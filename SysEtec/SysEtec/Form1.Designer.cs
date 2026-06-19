namespace SysEtec
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            usuáriosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            fornecedoresToolStripMenuItem = new ToolStripMenuItem();
            movimentaçõesToolStripMenuItem = new ToolStripMenuItem();
            entradaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            saídaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            relatóriosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem1 = new ToolStripMenuItem();
            produtosToolStripMenuItem1 = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            utilitáriosToolStripMenuItem = new ToolStripMenuItem();
            blocoDeNotasToolStripMenuItem = new ToolStripMenuItem();
            calculadoraToolStripMenuItem = new ToolStripMenuItem();
            catálogoDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            cotaçãoDeMoedaToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            suporteToolStripMenuItem = new ToolStripMenuItem();
            videosToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            STStatus = new StatusStrip();
            SLDataHora = new ToolStripStatusLabel();
            SLUsuario = new ToolStripStatusLabel();
            DataHora = new System.Windows.Forms.Timer(components);
            SLComputador = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            STStatus.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, movimentaçõesToolStripMenuItem, relatóriosToolStripMenuItem, utilitáriosToolStripMenuItem, ajudaToolStripMenuItem, sairToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1169, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usuáriosToolStripMenuItem, clientesToolStripMenuItem, produtosToolStripMenuItem, fornecedoresToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(107, 29);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // usuáriosToolStripMenuItem
            // 
            usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            usuáriosToolStripMenuItem.Size = new Size(221, 34);
            usuáriosToolStripMenuItem.Text = "Usuários";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(221, 34);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // produtosToolStripMenuItem
            // 
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(221, 34);
            produtosToolStripMenuItem.Text = "Produtos";
            // 
            // fornecedoresToolStripMenuItem
            // 
            fornecedoresToolStripMenuItem.Name = "fornecedoresToolStripMenuItem";
            fornecedoresToolStripMenuItem.Size = new Size(221, 34);
            fornecedoresToolStripMenuItem.Text = "Fornecedores";
            // 
            // movimentaçõesToolStripMenuItem
            // 
            movimentaçõesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { entradaDeProdutosToolStripMenuItem, saídaDeProdutosToolStripMenuItem });
            movimentaçõesToolStripMenuItem.Name = "movimentaçõesToolStripMenuItem";
            movimentaçõesToolStripMenuItem.Size = new Size(154, 29);
            movimentaçõesToolStripMenuItem.Text = "Movimentações";
            // 
            // entradaDeProdutosToolStripMenuItem
            // 
            entradaDeProdutosToolStripMenuItem.Name = "entradaDeProdutosToolStripMenuItem";
            entradaDeProdutosToolStripMenuItem.Size = new Size(278, 34);
            entradaDeProdutosToolStripMenuItem.Text = "Entrada de produtos";
            // 
            // saídaDeProdutosToolStripMenuItem
            // 
            saídaDeProdutosToolStripMenuItem.Name = "saídaDeProdutosToolStripMenuItem";
            saídaDeProdutosToolStripMenuItem.Size = new Size(278, 34);
            saídaDeProdutosToolStripMenuItem.Text = "Saída de produtos";
            // 
            // relatóriosToolStripMenuItem
            // 
            relatóriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clientesToolStripMenuItem1, produtosToolStripMenuItem1, vendasToolStripMenuItem });
            relatóriosToolStripMenuItem.Name = "relatóriosToolStripMenuItem";
            relatóriosToolStripMenuItem.Size = new Size(106, 29);
            relatóriosToolStripMenuItem.Text = "Relatórios";
            // 
            // clientesToolStripMenuItem1
            // 
            clientesToolStripMenuItem1.Name = "clientesToolStripMenuItem1";
            clientesToolStripMenuItem1.Size = new Size(187, 34);
            clientesToolStripMenuItem1.Text = "Clientes";
            // 
            // produtosToolStripMenuItem1
            // 
            produtosToolStripMenuItem1.Name = "produtosToolStripMenuItem1";
            produtosToolStripMenuItem1.Size = new Size(187, 34);
            produtosToolStripMenuItem1.Text = "Produtos";
            // 
            // vendasToolStripMenuItem
            // 
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(187, 34);
            vendasToolStripMenuItem.Text = "Vendas";
            // 
            // utilitáriosToolStripMenuItem
            // 
            utilitáriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { blocoDeNotasToolStripMenuItem, calculadoraToolStripMenuItem, catálogoDeProdutosToolStripMenuItem, cotaçãoDeMoedaToolStripMenuItem });
            utilitáriosToolStripMenuItem.Name = "utilitáriosToolStripMenuItem";
            utilitáriosToolStripMenuItem.Size = new Size(102, 29);
            utilitáriosToolStripMenuItem.Text = "Utilitários";
            // 
            // blocoDeNotasToolStripMenuItem
            // 
            blocoDeNotasToolStripMenuItem.Name = "blocoDeNotasToolStripMenuItem";
            blocoDeNotasToolStripMenuItem.Size = new Size(289, 34);
            blocoDeNotasToolStripMenuItem.Text = "Bloco de Notas";
            blocoDeNotasToolStripMenuItem.Click += blocoDeNotasToolStripMenuItem_Click;
            // 
            // calculadoraToolStripMenuItem
            // 
            calculadoraToolStripMenuItem.Name = "calculadoraToolStripMenuItem";
            calculadoraToolStripMenuItem.Size = new Size(289, 34);
            calculadoraToolStripMenuItem.Text = "Calculadora";
            calculadoraToolStripMenuItem.Click += calculadoraToolStripMenuItem_Click;
            // 
            // catálogoDeProdutosToolStripMenuItem
            // 
            catálogoDeProdutosToolStripMenuItem.Name = "catálogoDeProdutosToolStripMenuItem";
            catálogoDeProdutosToolStripMenuItem.Size = new Size(289, 34);
            catálogoDeProdutosToolStripMenuItem.Text = "Catálogo de Produtos";
            catálogoDeProdutosToolStripMenuItem.Click += catálogoDeProdutosToolStripMenuItem_Click;
            // 
            // cotaçãoDeMoedaToolStripMenuItem
            // 
            cotaçãoDeMoedaToolStripMenuItem.Name = "cotaçãoDeMoedaToolStripMenuItem";
            cotaçãoDeMoedaToolStripMenuItem.Size = new Size(289, 34);
            cotaçãoDeMoedaToolStripMenuItem.Text = "Cotação de moeda";
            cotaçãoDeMoedaToolStripMenuItem.Click += cotaçãoDeMoedaToolStripMenuItem_Click;
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { suporteToolStripMenuItem, videosToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(74, 29);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // suporteToolStripMenuItem
            // 
            suporteToolStripMenuItem.Name = "suporteToolStripMenuItem";
            suporteToolStripMenuItem.Size = new Size(177, 34);
            suporteToolStripMenuItem.Text = "Suporte";
            // 
            // videosToolStripMenuItem
            // 
            videosToolStripMenuItem.Name = "videosToolStripMenuItem";
            videosToolStripMenuItem.Size = new Size(177, 34);
            videosToolStripMenuItem.Text = "Videos";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(57, 29);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // STStatus
            // 
            STStatus.ImageScalingSize = new Size(24, 24);
            STStatus.Items.AddRange(new ToolStripItem[] { SLDataHora, SLUsuario, SLComputador });
            STStatus.Location = new Point(0, 598);
            STStatus.Name = "STStatus";
            STStatus.Size = new Size(1169, 28);
            STStatus.TabIndex = 3;
            STStatus.Text = "statusStrip1";
            // 
            // SLDataHora
            // 
            SLDataHora.Name = "SLDataHora";
            SLDataHora.Size = new Size(0, 21);
            // 
            // SLUsuario
            // 
            SLUsuario.Name = "SLUsuario";
            SLUsuario.Size = new Size(0, 21);
            // 
            // DataHora
            // 
            DataHora.Enabled = true;
            DataHora.Interval = 1000;
            DataHora.Tick += DataHora_Tick;
            // 
            // SLComputador
            // 
            SLComputador.Name = "SLComputador";
            SLComputador.Size = new Size(0, 21);
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(1169, 626);
            Controls.Add(STStatus);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu principal";
            WindowState = FormWindowState.Maximized;
            Load += FrmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            STStatus.ResumeLayout(false);
            STStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem usuáriosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem;
        private ToolStripMenuItem fornecedoresToolStripMenuItem;
        private ToolStripMenuItem movimentaçõesToolStripMenuItem;
        private ToolStripMenuItem entradaDeProdutosToolStripMenuItem;
        private ToolStripMenuItem saídaDeProdutosToolStripMenuItem;
        private ToolStripMenuItem relatóriosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem1;
        private ToolStripMenuItem produtosToolStripMenuItem1;
        private ToolStripMenuItem vendasToolStripMenuItem;
        private ToolStripMenuItem utilitáriosToolStripMenuItem;
        private ToolStripMenuItem blocoDeNotasToolStripMenuItem;
        private ToolStripMenuItem calculadoraToolStripMenuItem;
        private ToolStripMenuItem catálogoDeProdutosToolStripMenuItem;
        private ToolStripMenuItem cotaçãoDeMoedaToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem suporteToolStripMenuItem;
        private ToolStripMenuItem videosToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private StatusStrip STStatus;
        private ToolStripStatusLabel SLDataHora;
        private ToolStripStatusLabel SLUsuario;
        private System.Windows.Forms.Timer DataHora;
        private ToolStripStatusLabel SLComputador;
    }
}
