using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks; // Added for Task
using System.Numerics;
using System.Text.RegularExpressions;

namespace Thirdweb.Unity
{

    public class WalletConnector : MonoBehaviour
    {

        [Header("Connection UI Elements")]
        [SerializeField] private Button connectButton;

        [SerializeField] private TMP_Text statusText;
        [SerializeField] private ulong chainId = 80002;
        [SerializeField] private GameObject emailLoginCanvas;
        [SerializeField] private TMP_InputField emailAddressInputField;
        [SerializeField] private Button sendMagicLinkButton;

        [Header("Wallet Info UI")]
        [SerializeField] private GameObject walletInfoPanel;
        [SerializeField] private TMP_Text WalletAddressText;
        [SerializeField] private TMP_Text WalletBalanceText;

        // Start is called before the first frame update
        void Start()
        {
            emailLoginCanvas?.SetActive(false);

            // cursor is visible when interacting with wallet ui
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            // Hide wallet panel initially
            walletInfoPanel?.SetActive(false);
            // show connect button initially
            connectButton?.gameObject.SetActive(true);

            // hide status text initially
            statusText?.SetText("Connecting...");

            // set up connect button event listeners
            if (connectButton != null)
            {
                connectButton.onClick.RemoveAllListeners();
                connectButton.onClick.AddListener(ShowEmailLogin);
            }
            else
            {
                Debug.LogError("ConnectWallet Button is not assigned in the inspector.");
            }


            if (sendMagicLinkButton != null)
            {
                sendMagicLinkButton.onClick.RemoveAllListeners();
                sendMagicLinkButton.onClick.AddListener(SendMagicLink);
            }
            else
            {
                Debug.LogError("Send Magic Link Button is not assigned in the inspector.");
            }

            if (emailAddressInputField != null)
            {
                emailAddressInputField.onValueChanged.RemoveAllListeners();
                emailAddressInputField.onValueChanged.AddListener(OnEmailAddressChanged);
            }
            else
            {
                Debug.LogError("Email Address Input Field is not assigned in the inspector.");
            }
        }

        void ShowEmailLogin()
        {
            emailLoginCanvas?.SetActive(true);
            connectButton?.gameObject.SetActive(false);

            statusText?.SetText("Connecting...");

        }

        void OnEmailAddressChanged(string email)
        {
            // Enable the send button only if the email is valid
            sendMagicLinkButton.interactable = IsValidEmail(email);
        }

        bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        async void SendMagicLink()
        {
            string email = emailAddressInputField.text;
            if (!IsValidEmail(email))
            {
                statusText?.SetText("Please enter a valid email address.");
                return;
            }

            statusText?.SetText("Sending magic link...");

            var inAppWalletOptions = new InAppWalletOptions(email: email);

            var options = new WalletOptions(
                provider: WalletProvider.InAppWallet,
                chainId: 80002,
                inAppWalletOptions: inAppWalletOptions
            );

            try
            {
                var wallet = await ThirdwebManager.Instance.ConnectWallet(options);

                // Update UI after successful connection
                walletInfoPanel?.SetActive(true);
                connectButton?.gameObject.SetActive(false);
                string address = await wallet.GetAddress();
                WalletAddressText.text = "Wallet: " + FormatAddress(address);

                var balance = await wallet.GetBalance(chainId);
                Debug.Log("Type of Balance: " + balance);
                WalletBalanceText.text = "Balance: " + FormatBalance(balance) + " MATIC";

                statusText?.SetText("Connected!");
                emailLoginCanvas?.SetActive(false);
            }
            catch (System.Exception e)
            {
                Debug.LogError("Error connecting wallet: " + e.Message);
                statusText?.SetText("Error connecting wallet");
            }
        }
        string FormatAddress(string address)
        {
            if (string.IsNullOrEmpty(address) || address.Length < 10)
            {
                return address;
            }
            return address.Substring(0, 6) + "..." + address.Substring(address.Length - 4);
        }

        // New, flexible function that accepts a decimals parameter
        string FormatBalance(BigInteger balance, int decimals = 18){
            if (balance == null) return "0.0";

            string balanceStr = balance.ToString();

            if (balanceStr.Length <= decimals)
            {
                balanceStr = balanceStr.PadLeft(decimals + 1, '0');
            }

            string formattedStr = balanceStr.Insert(balanceStr.Length - decimals, ".");

            if (!formattedStr.Contains(".")) return formattedStr;

            formattedStr = Regex.Replace(formattedStr, @"\.0+$", "");
            formattedStr = Regex.Replace(formattedStr, @"(\.\d*?[1-9])0+$", "$1");

            return formattedStr;
        }
    }
}
