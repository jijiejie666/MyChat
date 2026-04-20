using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyChat.Client.Core;
using Avalonia.Threading;

namespace MyChat.Desktop.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _serverIp = "127.0.0.1";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _account = "";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _password = "";

        // ★ 加了一个默认值，用来验证 UI 绑定是否生效
        [ObservableProperty]
        private string _statusMessage = "👉 等待输入账号密码";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private bool _isBusy = false;

        public Action? LoginSuccess;
        public Action? RequestRegister;
        public Action? RequestForgetPassword;

        public LoginViewModel()
        {
        }

        public void HandleLoginResult(bool success, string msg)
        {
            IsBusy = false;
            if (success)
            {
                StatusMessage = "✅ 登录成功，正在跳转...";
                Task.Delay(500).ContinueWith(_ => Dispatcher.UIThread.InvokeAsync(() => LoginSuccess?.Invoke()));
            }
            else
            {
                StatusMessage = string.IsNullOrEmpty(msg) ? "⚠️ 账号或密码不正确" : $"⚠️ {msg}";
            }
        }

        private bool CanLogin => !string.IsNullOrWhiteSpace(Account) &&
                                 !string.IsNullOrWhiteSpace(Password) &&
                                 !IsBusy;

        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task Login()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Account) || string.IsNullOrWhiteSpace(Password))
            {
                StatusMessage = "⚠️ 请输入账号和密码";
                return;
            }

            try
            {
                IsBusy = true;
                StatusMessage = $"⏳ 正在连接到 {ServerIp}:5555 ...";

                bool connected = await Task.Run(() =>
                {
                    try
                    {
                        return ChatClient.Instance.ConnectAsync(ServerIp, 5555).Result;
                    }
                    catch { return false; }
                });

                if (!connected)
                {
                    StatusMessage = "⚠️ 无法连接服务器，请检查网络配置";
                    IsBusy = false;
                    return;
                }

                StatusMessage = "⏳ 正在验证身份...";
                ChatClient.Instance.Login(Account, Password);
            }
            catch (Exception ex)
            {
                StatusMessage = $"⚠️ 系统异常: {ex.Message}";
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void GoToRegister()
        {
            ResetState();
            RequestRegister?.Invoke();
        }

        [RelayCommand]
        private void GoToForgetPassword()
        {
            ResetState();
            RequestForgetPassword?.Invoke();
        }

        public void ResetState()
        {
            IsBusy = false;
            StatusMessage = "👉 等待输入账号密码";
        }
    }
}