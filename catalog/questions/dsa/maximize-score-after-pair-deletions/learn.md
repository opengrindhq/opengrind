## Pattern

Count what stays instead of what comes off. The order of the removals then stops mattering.

## Key insight

Every removed element is scored once, so the score is the total minus what stays. What stays is one element for an odd length and two neighbours for an even length. Any such block can stay, so leave the smallest.

## Questions that lead there

1. Show `question`. Which pairs can the first removal take, and what does each one score?
2. How would you find the best score with no cleverness at all? Show `every-order`, then step through it.
3. Each removal has three choices. How many routes is that for 20 elements?
4. Look at the last step. Three routes leave the 3. Why do they all score the same?
5. So if you know what stays, how do you get the score without the order?
6. How many elements stay when the length is odd? When it is even? Can the two that stay be far apart?
7. Pick any element in an odd length. Can you always take the others off and leave it? Show `one-stays`, then step through it. Ask what the orange pair is for.
8. Now take an even length, where the smallest element can't stay alone. Show `two-stay`, then step through it.
9. What changes when elements are negative?

## Traps

- **Subtracting the smallest single element for every length.** Ask how many elements stay when the length is even. Let them run `min-single-trap`.
- **Subtracting the two smallest elements, wherever they are.** Ask whether those two can both stay if they are far apart. Let them run `low-ends-even`.
- **Taking the best pair at each removal.** The pair that scores most now can force a worse block to stay. Let them run `sawtooth-mixed`.
- **Starting the smallest block at 0.** When every block is positive, nothing ever goes below 0. Let them run `falling`.
- **Checking only the blocks at even positions.** An odd count on each side is fine: take the first and the last together. Let them run `min-size-odd`.

## Prerequisites

- Arrays and a single pass over them.
- Odd and even numbers.
- Recursion, for the first approach only.
