# WinForms-overlay
Example that uses a simple method that allows using panels in WinForms to create a overlay.

- Uses MouseKeyHook to track keys
- UI From https://github.com/sincerelyryan/Winforms-Cheat-Menu

## How its done
A main form is created then color is changed to the color of the transparencykey. This allows for the background to be completely transparent.
A panel is over the form that is transparent and is topmost so it will always stay on top. MouseKeyHook is then used to track when Insert is pressed
which will then toggle the visibility of the panel.
