using UnityEngine;
using UnityEngine.UI;

class OSCSettingView : View
{
    [SerializeField] Dropdown dr_Dropdown;
    [SerializeField] Button bt_Create;
    [SerializeField] Button bt_Delete;
    [SerializeField] Button bt_Connect;
    [SerializeField] Button bt_Disconnect;
    [SerializeField] InputField if_OscIpAddress;
    [SerializeField] InputField if_OscPort;
    [SerializeField] InputField if_OscMessageAddress;
    [SerializeField] InputField if_MaxSendSignal;
    [SerializeField] Slider sl_MaxSendSignal;

    OSCSettingViewModel _OSCSettingViewModel;

    private void Start()
    {
        _OSCSettingViewModel = new OSCSettingViewModel();

        init_Area(dr_Dropdown);

        dr_Dropdown.onValueChanged.AddListener(delegate { Select_Area(dr_Dropdown); });
        bt_Create.onClick.AddListener(delegate { Add_Area(dr_Dropdown); });
        bt_Delete.onClick.AddListener(delegate { Remove_Area(dr_Dropdown); });
        bt_Connect.onClick.AddListener(_OSCSettingViewModel.Connect_OSC);
        bt_Disconnect.onClick.AddListener(_OSCSettingViewModel.Disconnect_OSC);
        if_OscIpAddress.onEndEdit.AddListener(delegate { if (DataManager.IsIp(if_OscIpAddress.text)) _OSCSettingViewModel.OSC_IP_Address = if_OscIpAddress.text; UpdateDisplay(); });
        if_OscPort.onEndEdit.AddListener(delegate { if (InputFieldTxtOnChanged(if_OscPort.text, out int v) && v >= 1 && v <= 65535) _OSCSettingViewModel.OSC_IP_Port = v; UpdateDisplay(); });
        if_OscMessageAddress.onEndEdit.AddListener(delegate { if (DataManager.IsPrefix(if_OscMessageAddress.text.TrimStart('/'))) _OSCSettingViewModel.OSC_Message_Address = if_OscMessageAddress.text.TrimStart('/'); UpdateDisplay(); });
        if_MaxSendSignal.onEndEdit.AddListener(delegate { if (InputFieldTxtOnChanged(if_MaxSendSignal.text, sl_MaxSendSignal, out int v)) _OSCSettingViewModel.Max_SendSignal = v; UpdateDisplay(); });
        sl_MaxSendSignal.onValueChanged.AddListener(delegate { _OSCSettingViewModel.Max_SendSignal = (int)sl_MaxSendSignal.value; UpdateDisplay(); });

        UpdateDisplay();
    }

    void init_Area(Dropdown dropdown)
    {
        dropdown.options.Clear();
        for (int i = 0; i < _OSCSettingViewModel.ModelCount; i++)
        {
            Dropdown.OptionData option = new Dropdown.OptionData();
            option.text = "Osc" + i;
            dropdown.options.Add(option); ;
            dropdown.value++;
        }

        Select_Area(dropdown);
    }

    void Select_Area(Dropdown dropdown)
    {
        _OSCSettingViewModel.ModelListNum = dropdown.value;
        UpdateDisplay();
    }

    void Add_Area(Dropdown dropdown)
    {
        Dropdown.OptionData option = new Dropdown.OptionData();
        option.text = "Osc" + dropdown.options.Count.ToString();
        dropdown.options.Add(option);
        _OSCSettingViewModel.Add_Model();
        dropdown.SetValueWithoutNotify(dropdown.options.Count - 1);
        dropdown.RefreshShownValue();
        Select_Area(dropdown);
    }

    void Remove_Area(Dropdown dropdown)
    {
        if (dropdown.options.Count != 0)
        {
            _OSCSettingViewModel.Remove_Model();

            dropdown.options.RemoveAt(dropdown.value);
            dropdown.value--;

            if (dropdown.options.Count == 0)
                dropdown.captionText.text = null;
            else
                for (int i = 0; i < dropdown.options.Count; i++)
                    dropdown.options[i].text = "Osc" + i.ToString();
            Select_Area(dropdown);
        }
    }

    override protected void UpdateDisplay()
    {
        bt_Delete.interactable = bt_Connect.interactable = bt_Disconnect.interactable = _OSCSettingViewModel.ModelCount > 0;
        sl_MaxSendSignal.SetValueWithoutNotify(_OSCSettingViewModel.Max_SendSignal);
        if_OscIpAddress.text = _OSCSettingViewModel.OSC_IP_Address;
        if_OscPort.text = _OSCSettingViewModel.OSC_IP_Port.ToString();
        if_OscMessageAddress.text = _OSCSettingViewModel.OSC_Message_Address;
        if_MaxSendSignal.text = _OSCSettingViewModel.Max_SendSignal.ToString();
    }
}
