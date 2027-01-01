You get a string `grades`. Each character is a grade from `A` to `F`. `A` is the highest grade and `F` is the lowest.

The grades fall on two sides. The high side is `A`, `B` and `C`. The low side is `D`, `E` and `F`.

<figure data-figure="question"></figure>

Count the grades on each side, repeats included. Then return one grade:

- If one side has more grades, return the highest grade from that side that appears in the string.
- If both sides have the same number, return the highest grade that appears anywhere in the string.

## Constraints

- `1 <= len(grades) <= 100000`
- every character of `grades` is one of `A`, `B`, `C`, `D`, `E` or `F`
