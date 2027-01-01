## Pattern

Measure something for every position in one walk, carrying it from the neighbor, then answer each index from the saved numbers.

## Key insight

The k values before an index never rise exactly when the unbroken run ending just before it is at least k long. Each run's length comes from its neighbor's with one comparison, and the other side is the same walk from the right.

## Questions that lead there

1. Show `question`. Which positions have three values on both sides?
2. Pick one of them. What would you check, by hand, to call it good? Does its own value matter?
3. Show `every-window`, then step through it. Which values does index 4 read that index 3 already read?
4. How many comparisons could that be for 100,000 values and a k of 25,000?
5. Stand at one position and look left. What single number would tell you whether the last k values never rise, for any k?
6. You know that number for the position before. How do you get it here? Show `falling-runs`, then step through it.
7. What happens to the number at a rise? Why does it go back to 1 and not 0?
8. Now the values after an index. Which way must that walk go, and why? Show `rising-runs`, then step through it.
9. With both lists ready, which two boxes settle index i? Show `two-looks`, then step through it.

## Traps

- **Comparing only the two values nearest the index.** A rise farther out is missed. Let them run `peak-trap`.
- **Treating equal values as a break.** Ask what "never rises" says about 5, 5. Let them run `all-equal-run`.
- **Reading the boxes at i itself.** That counts the index's own value in both windows. Let them run `high-values`, where the good index holds a value far above the ones beside it.
- **Starting the count at 0.** A single value is already a run of 1. Let them run `single-candidate`.
- **Filling the right side from left to right.** Each box needs the one after it, which isn't ready yet. Let them run `two-long-runs`.

## Prerequisites

- Arrays and a loop that runs from right to left.
- Keeping an answer per position in a second array.
