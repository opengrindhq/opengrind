## Pattern

Dynamic programming over subsequences, with one best sum for each length and each last number. A Fenwick tree over the values then finds the best earlier sum quickly.

## Key insight

A run is a choice of numbers in order that never goes down. To extend one, only its length, its last number and its sum matter. So for each length, keep the best sum of the runs ending at each value. A new number extends the best one that ends at its own value or less.

## Questions that lead there

1. Show `question`. Which three numbers would you choose, and why not the three largest?
2. A new number arrives. Which earlier numbers can come just before it? Does an equal one count?
3. To extend a run, what do you need to know about it? What can you forget?
4. Two runs have the same length and end at the same number. Which one is worth keeping?
5. Show `sums-by-length`, then step through it. Before each step, ask which columns turn green and what the new sums are. When the last number arrives, why does length 3 stay blank?
6. How many steps is that for 300 numbers and `k` of 300? What does each number ask again and again?
7. If the sums were stored by value, which stretch would a number read?
8. Show `longest-first`, then step through it. What would go wrong if length 1 were filled first?
9. Show `blocks` one stage at a time. Which blocks make up ranks 1 to 3? Which ones take a new sum at rank 3?
10. Show `sums-in-blocks`, then step through it. Before each step, ask what the green blocks give. When 1 arrives, why does block 4 keep its 4?

## Traps

- **Taking the k largest numbers.** Ask whether they stand in the right order. Let them run `sort-trap`.
- **Refusing equal numbers.** Ask whether a 3 may come after a 3. Let them run `equal-pair-trap`.
- **Starting the best sum at 0.** Ask what to return when every sum is negative. Let them run `negative-only-trap`.
- **Filling the shortest length first.** The number then extends itself. Let them run `sort-trap`: the 5 pairs with itself and gives 10, not 3.

## Prerequisites

- What a subsequence is, and how it differs from a stretch of neighbours.
- Lists and nested loops.
- For the last approach: sorting, and writing a number as a sum of powers of two.
