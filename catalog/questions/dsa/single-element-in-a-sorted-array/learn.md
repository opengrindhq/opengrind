## Pattern

Use a binary search when the answer sits at a boundary that you can test with one comparison: here, the point where pairs stop matching.

## Key insight

Before the single value, every pair starts on an even position. After it, every pair starts on an odd position. One comparison at the right spot tells you which side of the single value you are on.

## Questions that lead there

1. If the list had no single value, where would each pair start?
2. Pick a position at random. Does its partner sit before it or after it?
3. What changes about the pairs once you pass the single value?
4. If you test the middle and know which side the answer is on, what can you throw away?
5. What must the middle be before you compare it with its partner?
6. How many comparisons does the search need for 100,000 values?

## Traps

- **Comparing with the wrong partner.** Ask: "When the middle is the second value of a pair, who is its partner?" Let them run `middle-single`.
- **Starting the pairs at index one.** Ask: "Where does the first pair start?" Let them run `end-single`.
- **Single value at the end.** Ask: "What does the scan return if every pair matches?" Let them run `edge-values`.

## Prerequisites

- Binary search over a sorted array.
- Reasoning about index parity and small boundary cases.
