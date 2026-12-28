## Pattern

Think bit by bit, and walk from right to left, keeping the first index that holds each bit.

## Key insight

The largest OR from an index has every bit that appears from there on. The run must reach the first holder of each of those bits, so it ends at the farthest one. Moving left, the new element becomes the first holder of every bit it has, and the other bits keep theirs.

## Questions that lead there

1. Show `question`. The run grows from index 0. Can its OR ever get smaller? Why not?
2. So what is the largest OR from any index, without trying every run?
3. How would you find the shortest run that reaches it? Show `each-start`, then step through it.
4. Which elements get read again and again? How many reads is that for 100,000 elements?
5. Start at index 0 of the same list. Which element first gives the 1? The 2? The 4?
6. Which of those three decides where the run ends?
7. Suppose you know the first holder of each bit from index 2 on. You step left to index 1, which holds 2. What changes, and what stays?
8. So which direction should the walk go? Show `first-holders`, then step through it.
9. At index 1 the run ends sooner than it did from index 2. Why?
10. What if only zeros are left? How long is the run?
11. Could you stop once the OR equals the largest element left? Show `largest-value`, then step through it.

## Traps

- **Stopping at the largest element.** Ask whether 2 OR 1 is larger than both. Let them run `largest-value-trap`, then show the picture of that idea.
- **Keeping the last holder of a bit.** Ask whether the run from index 0 needs the final 2 when it starts with a 3. Let them run `example-1`: the last holder gives 4, and the answer is 3.
- **Looking only at the highest bit.** Ask what the smaller bits need. Let them run `bit-ladder`: every element brings a new bit, so the first run needs all four.
- **A length below one when only zeros are left.** With no bit seen, the farthest index is -1, so the sum gives 0 or less. Let them run `single-zero`: a run holds at least one element.

## Prerequisites

- Binary digits, and what the OR of two numbers gives.
- Testing one bit of a number with a shift and an AND.
- Walking an array from the last index to the first.
