## Count with a digit that starts at one

Each column name is a number written in base 26, with the letters A to Z standing for 1 to 26. The catch is that there is no zero digit. Column 26 is `Z`, not a blank and a `Z`. So before each step, subtract one. Then the remainder is always 0 to 25, and it maps to a letter from `A` to `Z`.

Repeat while the number is positive:

1. Subtract one.
2. Take the remainder after dividing by 26, and turn it into a letter.
3. Divide by 26.

The letters come out least significant first, so read them back to front at the end.

Take column 999:

| Step | Number before | After subtracting one | Remainder | Letter | Number after dividing |
|---|---|---|---|---|---|
| 1 | 999 | 998 | 10 | K | 38 |
| 2 | 38 | 37 | 11 | L | 1 |
| 3 | 1 | 0 | 0 | A | 0 |

The letters found are K, L, A. Reversed, the name is `ALK`. Check: 1 × 676 + 12 × 26 + 11 = 999.

The number shrinks by 26 each step, so there are about log base 26 of n steps: O(log n) time, and the same space for the letters.
