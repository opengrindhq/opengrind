## Pattern

Find two factors of a number that are as close together as possible, by searching from the middle.

## Key insight

The smaller factor can never be larger than the square root of the area. Searching down from there, the first factor that divides the area gives the closest pair. Every pair with a larger width sits further from the middle.

## Questions that lead there

1. If the width is the smaller side, how large can it be?
2. Which pair has its two sides closest together? Where would the sides meet if they were equal?
3. Starting from that point, how do you know a width divides the area?
4. Once one width divides the area, can a width further down give a smaller gap?

## Traps

- **Trying only two widths.** Ask how far below the root the nearest divisor might be. Let them run `round-thousand`.
- **Starting above the root.** Ask whether the length is still at least the width. Let them run `pronic-fifty-six`.
- **Rounding the length up.** Ask whether the width and length multiply back to the area. Let them run `prime-forty-one`.

## Prerequisites

- Integer division and remainders.
- What a factor is, and that factors come in pairs.
