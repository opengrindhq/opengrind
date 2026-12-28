## Pattern

Simulation: work out the only sensible order of presses, then replay it and write down what each press shows.

## Key insight

Key 2 reaches only the last letter, so each letter must be finished before the next one begins. A new letter always starts as a and moves one step a press. So the screens are the finished letters plus a, plus b, and so on, up to the letter we need.

## Questions that lead there

1. Show `question`. The screen is empty. Which key can you press first, and what appears?
2. You want c, and the screen shows a. What happens to that a if you press Key 1 now?
3. So when is it safe to add the next letter?
4. How many presses does c take, and can any press jump ahead? Show `each-letter` and step through it.
5. Why can't the letters share presses? What does that say about the total?
6. While you work on one letter, which part of the screen stays the same?
7. Show `every-press`, then step through it. Why does each row stop where it does?
8. The row for b goes through a again. Is that screen already in the list? Show `lost-screens` and step through it.
9. How many screens can one letter add at most? How many letters does each screen hold?

## Traps

- **Skipping a last letter seen before.** Ask what the screen shows after the second a. Let them run `twice-a`.
- **Stopping one step early.** Ask which screen shows the letter we need. Let them run `single-a`.
- **Starting the new letter from the one before it.** Ask what Key 1 adds, whatever is on the screen. Let them run `example-2`.
- **Going backwards from a to z.** Ask which way Key 2 moves a letter. Let them run `single-z`.

## Prerequisites

- A loop inside another loop.
- Taking the first letters of a string.
- Moving from a letter to the next one through its character code.
