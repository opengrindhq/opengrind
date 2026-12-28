## Pattern

Monotonic stack: find, for every element, how far it can reach before a smaller value blocks it on each side.

## Key insight

For a fixed smallest value, a longer subarray only makes the product bigger. So each element needs one test, on the widest subarray in which it is the smallest.

## Questions that lead there

1. Show `question`. Every element has to pass. Which single element decides whether a subarray is good?
2. How would you find a good subarray with no cleverness at all? Show `every-window`, then step through it.
3. About how many subarrays do 100,000 elements have?
4. When a subarray grows, its length goes up. What can happen to its smallest value?
5. Now fix one element as the smallest. Is a longer subarray ever worse for it?
6. So which subarrays of that element are worth testing? What stops the widest one from growing?
7. Which way can it reach? Show `one-sided`, then step through it.
8. If the widest one fails, what do you know about the shorter ones? Show `settled`, then step through it.
9. How can one pass find where every element stops? Which elements are still waiting for a right stop? Show `stops`, then step through it.
10. Two equal values stand side by side. Which of them gets the full width?

## Traps

- **Reaching only to the left.** Ask: "Can the subarray go on past the element that is its smallest?" Let them run `trap-one-sided`.
- **Stopping at equal values on both sides.** Ask: "In a row of equal values, does any of them get the whole row?" Let them run `example-2`.
- **Accepting a product equal to the threshold.** Ask: "Does above include equal?" Let them run `single-equal`.
- **Binary search on the length.** Ask: "If one length works, must the next one work too?" Let them run `dip-in-middle`, where only one length in the middle is good.
- **A product that overflows.** Ask how large a value times a length can get, and what a 32-bit integer does with it.

## Prerequisites

- Stacks, with push and pop.
- The length of a subarray from its first and last position.
- Adding up a loop's work over the whole run, not one pass at a time.
