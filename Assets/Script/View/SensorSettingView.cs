using UnityEngine;
using UnityEngine.UI;

class SensorSettingView : View
{
    [SerializeField] Dropdown dr_DropDown;
    [SerializeField] Button bt_Create;
    [SerializeField] Button bt_Connect;
    [SerializeField] Button bt_Disconnect;
    [SerializeField] Button bt_Delete;
    [SerializeField] InputField if_ipAddress;
    [SerializeField] InputField if_ZoomINOUT;
    [SerializeField] InputField if_XPosition;
    [SerializeField] InputField if_YPosition;
    [SerializeField] InputField if_RotateSensor;
    [SerializeField] Slider sl_ZoomINOUT;
    [SerializeField] Slider sl_XPosition;
    [SerializeField] Slider sl_YPosition;
    [SerializeField] Slider sl_RotateSensor;
    [SerializeField] Toggle tg_XFlip;
    [SerializeField] Toggle tg_YFlip;

    SensorSettingViewModel _sensorSettingViewModel;

    private void Start()
    {
        _sensorSettingViewModel = new SensorSettingViewModel();

        init_Hokuyo(dr_DropDown);

        dr_DropDown.onValueChanged.AddListener(delegate { Select_Hokuyo(dr_DropDown); });
        bt_Create.onClick.AddListener(delegate { Add_Hokuyo(dr_DropDown); });
        bt_Connect.onClick.AddListener(delegate { _sensorSettingViewModel.Connect_Sensor(); });
        bt_Disconnect.onClick.AddListener(delegate { _sensorSettingViewModel.Disconnect_Sensor(); });
        bt_Delete.onClick.AddListener(delegate { Remove_Hokuyo(dr_DropDown); });
        if_ipAddress.onEndEdit.AddListener(delegate { if (VirtualLidar.ValidSource(if_ipAddress.text)) _sensorSettingViewModel.Hokuyo_IP_Address = if_ipAddress.text; UpdateDisplay(); });
        if_ZoomINOUT.onEndEdit.AddListener(delegate { if (InputFieldTxtOnChanged(if_ZoomINOUT.text, sl_ZoomINOUT, out float v)) _sensorSettingViewModel.Zoom_IN_OUT = v; UpdateDisplay(); });
        if_XPosition.onEndEdit.AddListener(delegate { if (InputFieldTxtOnChanged(if_XPosition.text, sl_XPosition, out float v)) _sensorSettingViewModel.X_Position = v; UpdateDisplay(); });
        if_YPosition.onEndEdit.AddListener(delegate { if (InputFieldTxtOnChanged(if_YPosition.text, sl_YPosition, out float v)) _sensorSettingViewModel.Y_Position = v; UpdateDisplay(); });
        if_RotateSensor.onEndEdit.AddListener(delegate { if (InputFieldTxtOnChanged(if_RotateSensor.text, sl_RotateSensor, out float v)) _sensorSettingViewModel.Rotate_Camera_Value = v; UpdateDisplay(); });
        sl_ZoomINOUT.onValueChanged.AddListener(delegate { _sensorSettingViewModel.Zoom_IN_OUT = sl_ZoomINOUT.value; UpdateDisplay(); });
        sl_XPosition.onValueChanged.AddListener(delegate { _sensorSettingViewModel.X_Position = sl_XPosition.value; UpdateDisplay(); });
        sl_YPosition.onValueChanged.AddListener(delegate { _sensorSettingViewModel.Y_Position = sl_YPosition.value; UpdateDisplay(); });
        sl_RotateSensor.onValueChanged.AddListener(delegate { _sensorSettingViewModel.Rotate_Camera_Value = sl_RotateSensor.value; UpdateDisplay(); });
        tg_XFlip.onValueChanged.AddListener(delegate { _sensorSettingViewModel.X_Flip = tg_XFlip.isOn; UpdateDisplay(); });
        tg_YFlip.onValueChanged.AddListener(delegate { _sensorSettingViewModel.Y_Flip = tg_YFlip.isOn; UpdateDisplay(); });
    }

    void init_Hokuyo(Dropdown dropdown)
    {
        dropdown.options.Clear();
        for (int i = 0; i < _sensorSettingViewModel.ModelCount; i++)
        {
            Dropdown.OptionData option = new Dropdown.OptionData();
            option.text = "Hokuyo" + i;
            dropdown.options.Add(option); ;
            dropdown.value++;
        }

        Select_Hokuyo(dropdown);
    }

    void Select_Hokuyo(Dropdown select)
    {
        _sensorSettingViewModel.ModelListNum = select.value;
        UpdateDisplay();
    }
    
    void Add_Hokuyo(Dropdown dropdown)
    {
        Dropdown.OptionData option = new Dropdown.OptionData();

        option.text = "Hokuyo" + dropdown.options.Count.ToString();
        dropdown.options.Add(option);
        _sensorSettingViewModel.Add_SensorSettingModel();
        dropdown.SetValueWithoutNotify(dropdown.options.Count - 1);
        dropdown.RefreshShownValue();

        Select_Hokuyo(dropdown);
    }

    void Remove_Hokuyo(Dropdown select)
    {

        if (select.options.Count != 0)
        {
            _sensorSettingViewModel.Remove_SensorSettingModel();

            select.options.RemoveAt(select.value);
            select.value--;

            if(select.options.Count == 0)
                select.captionText.text = null;
            else
                for (int i = 0; i < select.options.Count; i++)
                    select.options[i].text = "Hokuyo" + i.ToString();

            Select_Hokuyo(select);
        }
    }

    override protected void UpdateDisplay()
    {
        bt_Delete.interactable = bt_Connect.interactable = bt_Disconnect.interactable = _sensorSettingViewModel.ModelCount > 0;
        if_ipAddress.text = _sensorSettingViewModel.Hokuyo_IP_Address;
        if_ZoomINOUT.text = _sensorSettingViewModel.Zoom_IN_OUT.ToString("F2");
        if_XPosition.text = _sensorSettingViewModel.X_Position.ToString("F2");
        if_YPosition.text = _sensorSettingViewModel.Y_Position.ToString("F2");
        if_RotateSensor.text = _sensorSettingViewModel.Rotate_Camera_Value.ToString("F2");
        sl_ZoomINOUT.SetValueWithoutNotify(_sensorSettingViewModel.Zoom_IN_OUT);
        sl_XPosition.SetValueWithoutNotify(_sensorSettingViewModel.X_Position);
        sl_YPosition.SetValueWithoutNotify(_sensorSettingViewModel.Y_Position);
        sl_RotateSensor.SetValueWithoutNotify(_sensorSettingViewModel.Rotate_Camera_Value);
        tg_XFlip.SetIsOnWithoutNotify(_sensorSettingViewModel.X_Flip);
        tg_YFlip.SetIsOnWithoutNotify(_sensorSettingViewModel.Y_Flip);
    }
}
