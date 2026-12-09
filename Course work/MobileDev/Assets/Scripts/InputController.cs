using Microsoft.Win32.SafeHandles;
using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class InputController : MonoBehaviour
{
    enum Currentminigame 
    {
        minigame1,
        minigame2,
        minigame3,
        mainMenu
    }
    [SerializeField]
    Currentminigame minigame = Currentminigame.mainMenu;
    public MiniGame1Manager manager1;
    public MiniGame2Manager manager2;
    public MiniGame3Manager manager3;

    // Definitions of touchs
    [SerializeField]
    float SwipeLength;
    [SerializeField]
    float holdTime;
    [SerializeField]
    Vector2 PinchStrechArea;
    Touch? LastTouch;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        EnhancedTouchSupport.Enable();
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {

        if (minigame == Currentminigame.minigame1 && manager1 != null)
        {
            Debug.Log(Touch.activeTouches.Count);
            if (Touch.activeTouches.Count <= 0)
            {
                LastTouch = null;
            }
            else
            {
                if (Touch.activeTouches.Count > 1)
                {
                    foreach(var touchs in Touch.activeTouches)
                    {
                        if (touchs.ended)
                        {
                            LastTouch = touchs;
                        }
                    }
                }
                Touch touch = Touch.activeTouches[0];
                if (touch.ended)
                {
                    if (touch.time - touch.startTime > holdTime)
                    {
                        //is a hold
                        manager1.actionController.Input(1);
                    }
                    else if (LastTouch != null)
                    {
                        Touch _lastTouch = LastTouch.Value;
                        if (((touch.screenPosition - touch.startScreenPosition).normalized + (_lastTouch.screenPosition - _lastTouch.startScreenPosition).normalized).magnitude < 0.5)
                        {
                            if((touch.startScreenPosition - _lastTouch.startScreenPosition).magnitude >(touch.screenPosition - _lastTouch.screenPosition).magnitude)
                            {

                                Debug.Log("Pinch");
                                manager1.actionController.Input(3);
                            }
                            else
                            {

                                Debug.Log("strech");
                                manager1.actionController.Input(4);
                            }
                        }
                    }
                    else if ((touch.screenPosition - touch.startScreenPosition).magnitude > SwipeLength)
                    {
                        // drag
                        manager1.actionController.Input(2);

                    }
                    else if (touch.time - touch.startTime < holdTime)
                    {
                        //tap
                        manager1.actionController.Input(0);
                    }
                }


            }
        }
        else if (minigame == Currentminigame.minigame2)
        {

        }
        else if (minigame == Currentminigame.minigame3)
        {
            foreach (var touch in Touch.activeTouches)
            {
                manager3.Tap(touch);
            }
        }
        
    }
       public void SetMiniGameState(int index)
       {
          index--;
          switch (index)
          {
            case 0:
                minigame = Currentminigame.minigame1;
                break;
            case 1:
                minigame = Currentminigame.minigame2;
                break;
            case 2:
                minigame = Currentminigame.minigame3;
                break;
            case 3:
                minigame = Currentminigame.mainMenu;
                break;
          }

       }


}
