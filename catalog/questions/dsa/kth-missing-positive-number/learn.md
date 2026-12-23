## Pattern

Binary search over a sorted list for the first place where a count that never drops reaches a target.

## Key insight

The number of missing values below an entry is its value minus its place in the list, counted from 1: `arr[i] - (i + 1)`. That count never drops along the list. So one count at the middle rules out about half of the entries. If `lo` entries lie below the answer, the answer is `k + lo`.

## Questions that lead there

1. Show `question`. Which is the first missing number here, and the second?
2. How would you find the k-th one with no cleverness at all? Show `count-up`, then step through it.
3. What did that walk never make use of about the list?
4. Show `count-below` with its entries only. Can you tell how many numbers are missing below 8 without visiting them? Which two facts about that entry do you need?
5. Reveal the rest of `count-below`. How do you write that count for the entry at index `i`?
6. Can the count drop from one entry to the next? Why not? Show `one-split`.
7. You count below the middle entry and get fewer than `k`. Where is the answer, and what can you rule out?
8. And if you get `k` or more? Show `halve`, then step through it.
9. You know how many entries lie below the answer. How does that give the answer? Show `add-back`.
10. What if even the last entry has fewer than `k` missing below it? Try `example-3`.

## Traps

- **Ignoring the numbers below the first entry.** Ask: "What is missing before the first entry?" Let them run `gap-before-start`.
- **Adding the list's length to k.** Ask: "Does every entry lie below the answer?" Let them run `shift-trap`.
- **Counting with value minus index.** With indexes from 0, that is one too many. Ask: "Is the entry itself missing?" Let them run `ends-before-entry`.
- **Starting hi on the last entry.** Ask: "What if no entry has k missing below it?" Let them run `example-3`.

## Prerequisites

- Binary search on a sorted array.
- Counting the whole numbers in a range.
