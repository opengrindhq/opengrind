## Pattern

A search over a sorted list for the first place where a running count reaches a target.

## Key insight

For each listed number, the count of missing numbers below it is its value minus its 1-based position (value minus index minus one). That count never goes down along the list. So the first entry where it reaches `k` can be found by searching, and the answer is `k` plus the number of entries before that entry.

## Questions that lead there

1. How many numbers below 6 are missing from the list 1, 6, 7? Can you get that count without listing them?
2. Does that count ever go down as you move along the list?
3. If it never goes down, what can you skip?
4. Given one position, how can you tell whether the answer lies before it or after it?
5. How many listed numbers sit before the answer? How does that turn a position into the answer?

## Traps

- **Ignoring the numbers below the first entry.** Ask: "What is missing before the first entry?" Let them run `gap-before-start`.
- **Adding the list's length to k.** Ask: "Does every listed number sit below the answer?" Let them run `shift-trap`.

## Prerequisites

- Binary search on a sorted array.
- Counting the whole numbers in a range.
