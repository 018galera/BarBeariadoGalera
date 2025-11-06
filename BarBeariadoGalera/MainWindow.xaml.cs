using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BarBeariadoGalera.Data;
using BarBeariadoGalera.Models;

namespace BarBeariadoGalera
{
    public partial class MainWindow : Window
    {
        private Agendamento _agendamentoSelecionado;

        public MainWindow()
        {
            InitializeComponent();

            // CORREÇÃO: Inicialização mais robusta do banco
            try
            {
                using (var context = new BarBeariadoGaleraContext())
                {
                    context.InitializeDatabase();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inicializar banco de dados: {ex.Message}",
                    "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            CarregarAgendamentos();
        }

        private void CarregarAgendamentos()
        {
            try
            {
                using (var context = new BarBeariadoGaleraContext())
                {
                    var agendamentos = context.Agendamentos
                        .OrderBy(a => a.DataHora)
                        .ToList();

                    dgAgendamentos.ItemsSource = agendamentos;

                    // CORREÇÃO: Feedback visual do número de agendamentos
                    if (agendamentos.Any())
                    {
                        this.Title = $"BARBEARIADO GALERA - {agendamentos.Count} agendamento(s)";
                    }
                    else
                    {
                        this.Title = "BARBEARIADO GALERA - Nenhum agendamento";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar agendamentos: {ex.Message}",
                    "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgAgendamentos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _agendamentoSelecionado = dgAgendamentos.SelectedItem as Agendamento;

            if (_agendamentoSelecionado != null)
            {
                // CORREÇÃO: Preenche todos os campos corretamente
                txtNomeCliente.Text = _agendamentoSelecionado.NomeCliente;
                txtServico.Text = _agendamentoSelecionado.Servico;
                dpData.SelectedDate = _agendamentoSelecionado.DataHora;
                btnExcluir.IsEnabled = true;

                // CORREÇÃO: Feedback visual
                txtNomeCliente.Focus();
            }
            else
            {
                btnExcluir.IsEnabled = false;
            }
        }

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validações
                if (string.IsNullOrWhiteSpace(txtNomeCliente.Text))
                {
                    MessageBox.Show("Por favor, informe o nome do cliente.", "Aviso",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtNomeCliente.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtServico.Text))
                {
                    MessageBox.Show("Por favor, informe o serviço.", "Aviso",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtServico.Focus();
                    return;
                }

                if (!dpData.SelectedDate.HasValue)
                {
                    MessageBox.Show("Por favor, selecione uma data.", "Aviso",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpData.Focus();
                    return;
                }

                if (dpData.SelectedDate.Value < DateTime.Now)
                {
                    MessageBox.Show("A data do agendamento deve ser futura.", "Data Inválida",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpData.Focus();
                    return;
                }

                if (txtNomeCliente.Text.Trim().Length < 2)
                {
                    MessageBox.Show("O nome do cliente deve ter pelo menos 2 caracteres.", "Nome Inválido",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtNomeCliente.Focus();
                    return;
                }

                using (var context = new BarBeariadoGaleraContext())
                {
                    var servicoDigitado = txtServico.Text.Trim();

                    if (_agendamentoSelecionado == null)
                    {
                        var novoAgendamento = new Agendamento
                        {
                            NomeCliente = txtNomeCliente.Text.Trim(),
                            Servico = servicoDigitado,
                            DataHora = dpData.SelectedDate.Value
                        };

                        context.Agendamentos.Add(novoAgendamento);
                        MessageBox.Show($"Agendamento salvo com sucesso! \n\nCliente: {novoAgendamento.NomeCliente}\nServiço: {novoAgendamento.Servico}\nData: {novoAgendamento.DataHora:dd/MM/yyyy HH:mm}",
                            "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        var agendamentoParaAtualizar = context.Agendamentos.Find(_agendamentoSelecionado.Id);
                        if (agendamentoParaAtualizar != null)
                        {
                            agendamentoParaAtualizar.NomeCliente = txtNomeCliente.Text.Trim();
                            agendamentoParaAtualizar.Servico = servicoDigitado;
                            agendamentoParaAtualizar.DataHora = dpData.SelectedDate.Value;

                            MessageBox.Show($"Agendamento atualizado com sucesso! \n\nCliente: {agendamentoParaAtualizar.NomeCliente}\nServiço: {agendamentoParaAtualizar.Servico}\nData: {agendamentoParaAtualizar.DataHora:dd/MM/yyyy HH:mm}",
                                "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }

                    context.SaveChanges();
                }

                CarregarAgendamentos();
                LimparFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar agendamento: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_agendamentoSelecionado == null)
                {
                    MessageBox.Show("Selecione um agendamento para excluir.", "Aviso",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var resultado = MessageBox.Show(
                    $" CONFIRMAR EXCLUSÃO \n\nCliente: {_agendamentoSelecionado.NomeCliente}\nServiço: {_agendamentoSelecionado.Servico}\nData: {_agendamentoSelecionado.DataHora:dd/MM/yyyy HH:mm}\n\nTem certeza que deseja excluir este agendamento?",
                    "Confirmação de Exclusão - BARBEARIADO GALERA",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (resultado == MessageBoxResult.Yes)
                {
                    using (var context = new BarBeariadoGaleraContext())
                    {
                        var agendamentoParaExcluir = context.Agendamentos.Find(_agendamentoSelecionado.Id);
                        if (agendamentoParaExcluir != null)
                        {
                            context.Agendamentos.Remove(agendamentoParaExcluir);
                            context.SaveChanges();
                        }
                    }

                    MessageBox.Show("Agendamento excluído com sucesso! ", "Sucesso",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    CarregarAgendamentos();
                    LimparFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir agendamento: {ex.Message}", "Erro",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnLimpar_Click(object sender, RoutedEventArgs e)
        {
            LimparFormulario();
        }

        private void LimparFormulario()
        {
            txtNomeCliente.Clear();
            txtServico.Clear();
            dpData.SelectedDate = null;
            _agendamentoSelecionado = null;
            dgAgendamentos.SelectedItem = null;
            btnExcluir.IsEnabled = false;
            txtNomeCliente.Focus();
        }
    }
}



//Este código é o controle da tela principal.
//Ele se conecta ao banco de dados da barbearia, lista todos os agendamentos e permite cadastrar, editar e excluir de forma simples.
//Cada botão da tela chama uma função específica, e o sistema ainda faz validações automáticas e mostra mensagens de sucesso ou erro para o usuário