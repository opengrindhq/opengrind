## Pattern

Build the answer in two halves, one going down and one going back up, with a single function that carries a flag for which half it is in.

## Key insight

Each step does one small job: write the current value, then hand the rest of the work to a smaller call. The flag tells that call which half it is in. The bottom value is the first value that is not positive. It is written once, on the way down, and the climb starts from it.

## Questions that lead there

1. Write the series by hand for N = 6 and K = 2. Which value ends the descent?
2. What is the next value after the bottom, and how do you know the climb is over?
3. If the work for one value is always the same, what does the rest of the work look like?
4. How would a call tell whether it is going down or going up?
5. What should a call do on the first value that is not positive?

## Traps

- **Running past the zero.** When K divides N, the bottom is exactly zero. Ask whether zero counts as positive. Let them run `divides-evenly`.
- **Losing the bottom value.** Ask what the series should show when N equals K. Let them run `two-equal`.
- **Stopping the climb early.** Ask what the last value of the climb must be. Let them run `two-steps`.

## Prerequisites

- Recursion with a base case, or a clear idea of what a function call does with its arguments.
- Arithmetic with negative numbers.
