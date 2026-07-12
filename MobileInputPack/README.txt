
Mobile Input Scripts - Simple Documentation

Overview
This system provides simple mobile input controls for Unity UI:
- Joystick
- Touch field
- Hold button

They use Unity's EventSystem and work on touch devices.


JOYSTICK

Base class: BaseJoystick

The joystick returns a direction vector based on where the handle is dragged.

Example:
Vector2 direction = joystick.Direction;

Values range from -1 to 1.

Examples:
(0,1)   = up
(0,-1)  = down
(1,0)   = right
(-1,0)  = left

The joystick handle moves inside a radius and resets when released.


JOYSTICK TYPES

FixedJoystick
A joystick that stays in one position.
Typical use: movement joystick on the left side.

FloatingJoystick
The joystick appears where the player touches.
Steps:
1. Player touches screen
2. Joystick appears there
3. Disappears when released

DynamicJoystick
The joystick moves its base when dragged too far.
This prevents the player from reaching the edge of the joystick.


TOUCH FIELD

TouchField detects drag movement.

Typical uses:
- camera rotation
- looking around
- swipe input

Get movement with:
Vector2 delta = touchField.Delta;


HOLD BUTTON

HoldButton detects if a button is currently being held down.

Example:
if (holdButton.IsPressed)
{
    // button is being held
}


EXAMPLE USAGE

Vector2 move = joystick.Direction;
Vector2 look = touchField.Delta;

if (attackButton.IsPressed)
{
    Attack();
}


TYPICAL MOBILE LAYOUT

Left side  -> Joystick
Right side -> TouchField
Buttons    -> HoldButton


This system provides simple mobile controls without extra packages.
