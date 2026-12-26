## Pattern

Check that the input is valid first, then name it. Here three checks decide whether there is a triangle, and a count of different lengths names it.

## Key insight

Only the longest side can be too long for the other two, and it can be in any place. So check every side against the other two together. Equal sides say which kind of triangle it is, but they can't make one.

## Questions that lead there

1. Show `question`. What are the four answers, and which one is not a triangle?
2. Two sides of 4 and one of 9. Is that isosceles? Try to draw it.
3. Show `can-they-meet`, one set at a time. When do the shorter two meet, when do they only touch, and when is there a gap?
4. The sides come in any order. Which side should we check?
5. Show `three-checks`, then step through it. At each step, ask which side is being checked and what the other two reach.
6. All three checks passed. How do we tell equilateral, isosceles and scalene apart?
7. Show `one-check-fails`, then step through it. Why was it easy for the first two sides to pass? Which side can fail?
8. What happens when the other two are exactly as long as the side?

## Traps

- **Trusting equal sides.** Ask: "Can those two sides reach across the long one?" Let them run `equal-pair-trap`.
- **Checking the third side only.** Ask: "What if the longest side comes first?" Let them run `first-two-trap`.
- **Accepting a flat line.** Ask: "Where do sides 1 and 2 meet, if the third is 3?" Let them run `flat-line`.

## Prerequisites

- Adding and comparing numbers.
- Counting the different values in a short list.
