using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TravelToSceneManager : NetworkBehaviourSingleton<TravelToSceneManager>
{
    //credit to that documentation right here https://docs-multiplayer.unity3d.com/netcode/current/basics/scenemanagement/using-networkscenemanager/
    #if UNITY_EDITOR
        public UnityEditor.SceneAsset GameSceneAsset;
        public UnityEditor.SceneAsset MainMenuSceneAsset;
        private void OnValidate()
        {
            if (GameSceneAsset != null)
                gameSceneName = GameSceneAsset.name;
            if(mainMenuSceneName != null)
                mainMenuSceneName = MainMenuSceneAsset.name;

        }
    #endif
    [SerializeField] private string gameSceneName;
    [SerializeField] private string mainMenuSceneName;

    public void TravelToGameScene() => TravelToScene(gameSceneName);
    public void TravelToLobby() => TravelToScene(mainMenuSceneName);
    private void TravelToScene(string _sceneName)
    {
        //credit to that documentation right here https://docs-multiplayer.unity3d.com/netcode/current/basics/scenemanagement/using-networkscenemanager/
        if (IsServer && !string.IsNullOrEmpty(_sceneName))
        {
            SceneEventProgressStatus _status = NetworkManager.Singleton.SceneManager.LoadScene(_sceneName, LoadSceneMode.Single);
            if(_status != SceneEventProgressStatus.Started)
                Debug.LogWarning($"Failed to load {_sceneName} " + $"with a {nameof(SceneEventProgressStatus)}: {_status}");
        }
    }
}
