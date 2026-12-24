## Pattern

Walk from the right and count by value: each step asks how many numbers already passed are below this one, and a Fenwick tree keeps that count quick to read and to change.

## Key insight

When you walk from the right, the numbers already passed are exactly the ones after the current number. So its answer is how many of them are smaller. That is a sum over the values below it, and blocks of values make the sum a few additions.

## Questions that lead there

1. Show `question`. Why is the count for the first 3 two and not three?
2. How would you find the counts with no cleverness? Show `every-pair`, then step through it. How many pairs is that for 100,000 numbers?
3. From which end could you walk so that the numbers after the current one are already known?
4. If you kept those numbers sorted, where would the smaller ones be? Show `keep-in-order`, then step through it.
5. At its last step, why does the new 3 go in before the other 3?
6. The search is quick. What is slow about the insert, and on which list is it worst?
7. Do we need the numbers themselves, or only how many are below a value? There are 20,001 possible values. What could you keep for each?
8. Show `blocks` up to the values each block counts. How many positions does block 6 count, and why?
9. Which blocks add up to everything below 3? Now show the blocks one read adds up.
10. Then 3 is stored. Which blocks must go up? Now show them.
11. Show `count-with-blocks`, then step through it. Which block holds the other 3, and why isn't it blue?
12. Values can be negative. What would you add to each so that the smallest lands at position 1?

## Traps

- **Counting equal values as smaller.** Ask: "Is a value smaller than an equal copy of itself?" Let them run `equal-trap`.
- **Looking at the values before each position.** Ask which side of each value the question is about. Let them run `looks-left-trap`.
- **Letting the smallest value land at position 0.** Ask which position −10,000 gets, and what the block size of 0 is. Let them run `value-limits`: the store step never ends.

## Prerequisites

- Binary search over a sorted list.
- Prefix sums, and counting with an array indexed by value.
- Writing a small number as a sum of powers of two.
