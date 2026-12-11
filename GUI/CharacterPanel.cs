using MAI2.Util;
using Manager;
using MelonLoader;
using SinmaiAssist.Utils;
using System;
using System.Linq;
using UnityEngine;

namespace SinmaiAssist.GUI
{
    public static class CharacterPanel
    {
        private static string _charaIdInput = "";
        public static void OnGUI()
        {
            GUILayout.Label("Character Manager", MainGUI.Style.Title);

            UserData player1 = null;
            UserData player2 = null;

            try
            {
                player1 = Singleton<UserDataManager>.Instance.GetUserData(0);
                player2 = Singleton<UserDataManager>.Instance.GetUserData(1);
            }
            catch
            {
                GUILayout.Label("UserData not available");
                return;
            }

            GUILayout.Label($"1P: {player1.Detail.UserName} ({player1.Detail.UserID})", MainGUI.Style.Text);
            GUILayout.Label($"2P: {player2.Detail.UserName} ({player2.Detail.UserID})", MainGUI.Style.Text);

            GUILayout.Label("Selected Character Max Level", MainGUI.Style.Title);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("1P", MainGUI.Style.Button)) MaxCharacterLevel(0);
            if (GUILayout.Button("2P", MainGUI.Style.Button)) MaxCharacterLevel(1);
            GUILayout.EndHorizontal();

            GUILayout.Label("Set Same Character", MainGUI.Style.Title);
            GUILayout.BeginHorizontal();
            GUILayout.Label(
                "ID",
                new GUIStyle(MainGUI.Style.Text)
                {
                    fixedWidth = 50
                });
            _charaIdInput = GUILayout.TextField(_charaIdInput);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("1P", MainGUI.Style.Button)) SetSameCharacter(0, _charaIdInput);
            if (GUILayout.Button("2P", MainGUI.Style.Button)) SetSameCharacter(1, _charaIdInput);
            GUILayout.EndHorizontal();

            GUILayout.Label("Current Characters", MainGUI.Style.Title);
            GUILayout.BeginHorizontal();
            DrawCharaSlot(player1, "1P");
            DrawCharaSlot(player2, "2P");
            GUILayout.EndHorizontal();
        }

        private static void DrawCharaSlot(UserData userData, string player)
        {
            GUILayout.Label(player, MainGUI.Style.Text);
            GUILayout.BeginVertical();
            foreach (var charaId in userData.Detail.CharaSlot)
            {
                var chara = userData.CharaList.FirstOrDefault(x => x.ID == charaId);

                if (chara != null)
                {
                    GUILayout.Label(
                        $"ID:{chara.ID}  Lv:{chara.Level}",
                        MainGUI.Style.Text);
                }
            }
            GUILayout.EndVertical();
        }

        private static void SetSameCharacter(long index, string input)
        {
            UserData userData =
                Singleton<UserDataManager>.Instance.GetUserData(index);

            if (userData.IsGuest())
            {
                GameMessageManager.SendMessage(
                    (int)index,
                    "Guest Account\nUnable to set character");

                return;
            }

            try
            {
                if (!int.TryParse(input, out int charaId))
                {
                    GameMessageManager.SendMessage(
                        (int)index,
                        $"Invalid Character ID\n{input}");

                    return;
                }

                // 确保拥有该角色
                userData.AddCollections(
                    UserData.Collection.Chara,
                    charaId,
                    false);

                int[] slots = new int[5];

                for (int i = 0; i < slots.Length; i++)
                {
                    slots[i] = charaId;
                }

                userData.Detail.CharaSlot = slots;

                GameMessageManager.SendMessage(
                    (int)index,
                    $"Set Same Character\nID:{charaId}");
            }
            catch (Exception e)
            {
                GameMessageManager.SendMessage(
                    (int)index,
                    "Unknown error");

                MelonLogger.Error(e);
            }
        }

        private static void MaxCharacterLevel(long index)
        {
            UserData userData = Singleton<UserDataManager>.Instance.GetUserData(index);

            if (userData.IsGuest())
            {
                GameMessageManager.SendMessage(
                    (int)index,
                    "Guest Account\nUnable to set character level");

                return;
            }

            try
            {
                foreach (var charaId in userData.Detail.CharaSlot)
                {
                    var chara = userData.CharaList
                        .FirstOrDefault(x => x.ID == charaId);

                    if (chara != null)
                    {
                        chara.AddLevel(999999 - chara.Level);
                    }
                }

                GameMessageManager.SendMessage(
                    (int)index,
                    "Max Character Level\nAll selected characters set to 999999");
            }
            catch (Exception e)
            {
                GameMessageManager.SendMessage(
                    (int)index,
                    "Unknown error");

                MelonLogger.Error(e);
            }
        }
    }
}