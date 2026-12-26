## Pattern

Take the smallest item again and again from a list that changes after each take. Scan when the list is short, and use a min-heap when it is long.

## Key insight

An operation changes one number, and that number may stop being the smallest. So every operation has to find the smallest again. A min-heap of (number, index) pairs keeps it in front, and comparing the index second settles ties the way the rule asks.

## Questions that lead there

1. Show `question`. Which number does the first operation change, and what does the list look like after it?
2. Which number does the second operation change? Two of them tie, so what does the rule say?
3. How would you find the smallest number with no cleverness at all? Show `scan`, then step through it.
4. When the second 3 is read, why does blue stay where it is? Then step through `later-tie`, where it moves.
5. Could we look for the smallest only once? Ask for a guess, then step through `look-once`.
6. How many numbers does the scan read in all, for 10 operations on 100 numbers? Is that too many?
7. Now imagine a million numbers and many operations. How many numbers changed since the last scan?
8. What would you want to have in front of you before each operation? Show `pairs` at its start.
9. Why does each number carry its index? Step through `pairs`, and before each operation ask which pair comes out.

## Traps

- **Looking for the smallest only once.** Ask: "Is the number you multiplied still the smallest?" Let them run `rank-shift-trap`.
- **Letting an equal number take over.** Ask which of two equal numbers the rule picks, and what `<=` would do. Let them run `tie-index-trap`.
- **Returning the heap's own order.** Ask: "Which index does the front pair belong to?" Let them run `example-1`.

## Prerequisites

- Finding the smallest number in a list with one loop.
- What a heap does: it gives back its smallest item, and takes in a new one, in O(log n) time.
