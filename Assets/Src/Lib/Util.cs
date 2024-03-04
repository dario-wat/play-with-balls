using System;

public static class Util {

  public static void Require(bool condition, string message = "") {
    if (!condition) {
      throw new Exception(message);
    }
  }
}