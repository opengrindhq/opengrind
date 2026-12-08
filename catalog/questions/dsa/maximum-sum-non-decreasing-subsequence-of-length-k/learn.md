## Pattern

Subsequence dynamic programming where the state is the run length and the last value.

## Key insight

A run of length l can only be extended by a later element at least as big as its last value. So for each length, keep the best sum indexed by value, and answer each element with one prefix query per length.

## Questions that lead there

1. Write the plain brute force. For each element, which earlier elements can it follow?
2. If you knew the best run of length 2 ending at each earlier element, what would you do with a new element?
3. In what order should the lengths be processed for one element? What goes wrong if an element extends itself?
4. Values can repeat and can be negative. Which comparison is right for a value that may follow another?
5. How could you find the best run of length l ending at or below a value quickly?

## Traps

- **Sorting the values and taking the largest k.** Let them run `sort-trap`; the chosen values must keep their order.
- **Requiring strictly rising values.** Let them run `equal-pair-trap`; equal neighbours are allowed.
- **Starting the best sum at zero.** Let them run `negative-only-trap`; when every choice is negative, the answer is negative.

## Prerequisites

- Longest non-decreasing subsequence with dynamic programming.
- Prefix maximum queries, and how a binary indexed tree answers them in logarithmic time.
