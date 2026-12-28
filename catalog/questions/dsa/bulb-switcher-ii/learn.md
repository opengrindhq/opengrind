## Pattern

Count the end states, not the paths to them. Presses that cancel leave only a few separate switches.

## Key insight

A second press of a button undoes the first, and buttons 2 and 3 together do what button 1 does. That leaves three switches, so at most eight patterns. The first three bulbs already tell the eight apart.

## Questions that lead there

1. Show `question`. With no presses at all, how many patterns are there? And after one press?
2. With 1,000 presses, how many ways can they go? Do we need to know every way?
3. Two different ways lead to the same pattern. Does the next press care which one we took? Show `every-press`, then step through it.
4. How many patterns do we ever hold at once? What does pressing one button twice do?
5. So what about each button really matters: how often it was pressed, or only whether that was odd or even?
6. Show `wiring`, then step through it up to button 3. What do buttons 2 and 3 do together?
7. How many separate switches are left, and how many patterns can they make? Which bulbs tell them apart? Show the last step.
8. Does a bigger room ever have more patterns than a room with three bulbs?
9. Which of the eight can two presses reach? Show `growth`, then step through it. Why is one cell red?
10. Can the count drop again after it reaches 8?
11. What changes when bulb 3 isn't there? Show `small-room`, then step through it.

## Traps

- **Jumping to 8 at two presses.** Ask: "Which two presses do what button 4 does alone?" Let them run `three-bulbs-two-presses`.
- **Treating a small room like a big one.** Ask what buttons 3 and 4 do when there are only two bulbs. Let them run `two-bulbs-one-press`.
- **Returning 0 for no presses.** The bulbs as they are make one pattern. Let them run `three-bulbs-no-press`.
- **Keeping patterns from earlier presses.** Every press must be used, so each press starts a new list. Ask whether all on is possible after one press. Let them run `big-room-one-press`.

## Prerequisites

- Odd and even numbers, and the remainder after dividing.
- Lists and sets that keep each value once.
