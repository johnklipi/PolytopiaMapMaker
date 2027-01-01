using PolytopiaMapManager.Data;
using UnityEngine;

namespace PolytopiaMapManager.UI.Picker;
internal class MapPicker : PickerBase
{
    private const float PREVIEW_SIZE = 140f;
    private const float PREVIEW_ICON_SIZE = 0.95f;

    internal override string HeaderKey => "mapmaker.choose.map";
    internal override bool UseRightRow => true;
    internal override Vector2 ChoiceButtonSize => new Vector2(PREVIEW_SIZE, PREVIEW_SIZE);
    internal override Vector2? ChoiceCellSize => new Vector2(PREVIEW_SIZE, PREVIEW_SIZE);

    internal override Sprite GetIcon()
    {
       return PolyMod.Registry.GetSprite("map_icon")!;
    }

    internal override void CreatePopupButtons(ref float num, SelectViewmodePopup selectViewmodePopup, GameState gameState)
    {
        List<string> maps = IO.GetAllMaps();
        MapIconCache.RemoveMissing(maps);

        for (int index = 0; index < maps.Count; index++)
        {
            Sprite icon = MapIconCache.Get(maps[index]) ?? GetIcon();
            CreateChoiceButton(selectViewmodePopup, maps[index], index, ref num,
                id => ShowMapPopup(maps[id], selectViewmodePopup, gameState),
                ColorUtil.SetAlphaOnColor(Color.black, 0.6f),
                (button, id) => SetIcon(button, icon, PREVIEW_ICON_SIZE));
        }
    }

    private void ShowMapPopup(string name, SelectViewmodePopup mapList, GameState gameState)
    {
        BasicPopup popup = PopupManager.GetBasicPopup();
        popup.Header = name;
        popup.Description = Localization.Get("mapmaker.map.action");
        popup.SetTopRightDeclineButton(Localization.Get("mapmaker.map.delete"), (Action)ConfirmDelete);
        popup.buttonData = new PopupBase.PopupButtonData[]
        {
            new PopupBase.PopupButtonData("buttons.back", PopupBase.PopupButtonData.States.None, (Action)delegate{}, -1, true, null),
            new PopupBase.PopupButtonData("mapmaker.map.open", PopupBase.PopupButtonData.States.None, (Action)Open, -1, true, null)
        };
        popup.Show();

        void Open()
        {
            Editor.ConfirmDiscard(() =>
            {
                mapList.Hide();
                LoadMap(name, gameState);
            });
        }

        void ConfirmDelete()
        {
            ShowDeletePopup(name, mapList);
        }
    }

    private void ShowDeletePopup(string name, SelectViewmodePopup mapList)
    {
        BasicPopup popup = PopupManager.GetBasicPopup();
        popup.Header = Localization.Get("mapmaker.map.delete.confirm");
        popup.Description = Localization.Get("mapmaker.map.delete.desc", new Il2CppSystem.Object[] { name });
        popup.buttonData = new PopupBase.PopupButtonData[]
        {
            new PopupBase.PopupButtonData("buttons.back", PopupBase.PopupButtonData.States.None, (Action)delegate{}, -1, true, null),
            new PopupBase.PopupButtonData("mapmaker.map.delete", PopupBase.PopupButtonData.States.None, (Action)Delete, -1, true, null)
        };
        popup.MainButton.SetStyle(UIButtonBase_UI2.ButtonStyle.Delete);
        popup.Show();

        void Delete()
        {
            if(!IO.DeleteMap(name))
                return;

            if(Main.MapSaved && Main.MapName == name)
            {
                Main.MapSaved = false;
                Main.UnsavedChanges = true;
            }
            mapList.Hide();
            button!.OnClicked.Invoke(button.id, null);
        }
    }

    private void LoadMap(string name, GameState gameState)
    {
        MapInfo? mapInfo = IO.LoadMap(name);
        if(mapInfo != null)
            OpenMap(name, mapInfo, gameState);
    }

    internal void OpenMap(string name, MapInfo mapInfo, GameState gameState)
    {
        Loader.chosenMap = mapInfo;
        Main.MapName = name;
        Main.MapSaved = true;
        Main.UnsavedChanges = false;
        Loader.LoadMapInState(ref gameState, Loader.chosenMap);
        Main.currCapitals = Loader.chosenMap.capitals;
        GameManager.Client.UpdateGameState(gameState, PolytopiaBackendBase.Game.StateUpdateReason.Unknown);
        History.Reset(gameState);
        base.Update(gameState.GameLogicData);
    }
}
