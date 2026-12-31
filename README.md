# Descent

A 2D endless dropper for Android, made in Unity 6.7 (6000.7).
You fall down the screen, land on rising platforms, and stay away from the spikes at the top and the drop at the bottom.

This replaces the older game in this repo, The Cube Fall. That version is still in the Git history.

## Open the project

1. Install Unity 6000.7 with Android Build Support from Unity Hub.
2. In Unity Hub, click **Add** and pick this folder.
3. Open `Assets/Scenes/MainMenu.unity` and press Play.
4. In the Game view, pick a portrait size such as 720x1280.

## Controls

- Phone: hold the left or right half of the screen to move. Double tap, or press the button, to use your scorestreak.
- Computer: arrow keys or A and D to move. Double click for the scorestreak.

## Where things are

| Folder | What is in it |
| --- | --- |
| `Assets/Scenes` | Main menu and the three levels |
| `Assets/Prefabs` | Player, HUD, and every platform |
| `Assets/Scripts/Core` | Level rules, saved settings, camera |
| `Assets/Scripts/Player` | Movement and input |
| `Assets/Scripts/Platforms` | One script per special platform |
| `Assets/Scripts/UI` | Main menu, score, pause menu |
| `Assets/Art`, `Assets/Sounds` | Pictures and audio |

To change difficulty, open a level scene, click the **Level** object, and edit **Stages** in the Inspector. No code needed.

## Size guide

100 pixels in the old Godot project = 1 unit here.

## Credits

`BG Music.mp3` is [Upbeat Sci-Fi Intro](https://opengameart.org/content/upbeat-sci-fi-intro), under [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/).
