## Pattern

Search over the answer itself: guess a value, check whether it works, and use the result to halve the range of guesses.

## Key insight

If a speed works, every faster speed works too. Because of that order, the speeds split cleanly into "too slow" and "fast enough", and a binary search finds the boundary between them in a few dozen checks.

## Questions that lead there

1. If a speed works, does a faster one also work? What does that say about the set of working speeds?
2. For one speed, how do you count the hours? What does a heap of 5 take at speed 3?
3. What is the smallest range you can start from, and what is the largest speed you ever need?
4. When a guess works, which half of the range can you throw away, and why?
5. How many guesses does a range of a billion need?

## Traps

- **Averaging the fruit.** Ask: "Does the total tell you what each heap needs?" Let them run `averaging-trap`.
- **Rounding hours down.** Ask: "Does a heap of 5 finish in one hour at speed 3?" Let them run `rounding-trap`.
- **Setting the top of the range too low.** Ask whether the answer can be as large as the biggest heap. Let them run `value-limits-pair`.

## Prerequisites

- Integer division, and rounding up with it.
- Binary search over a sorted range of yes and no answers.
