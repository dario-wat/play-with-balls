using System;
using UnityEngine;

public class Screen {
  private static Screen instance;

  public readonly float width;
  public readonly float height;

  private Screen() {
    var mainCamera = Camera.main;

    if (mainCamera != null) {
      float cameraHeight = mainCamera.orthographicSize * 2f;
      float cameraWidth = cameraHeight * mainCamera.aspect;

      width = cameraWidth;
      height = cameraHeight;
    } else {
      throw new Exception("Camera not found!");
    }
  }

  public static Screen Instance {
    get {
      instance ??= new Screen();
      return instance;
    }
  }
}