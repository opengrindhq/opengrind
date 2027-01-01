## Pattern

A greedy count: find what forces the number of groups, then check that many groups can be filled.

## Key insight

Copies of one value must go to different subsequences, so the highest count is the fewest subsequences that can work. They can all be filled exactly when that count times `k` is at most the length of the array.

## Questions that lead there

1. Show `question`. Can the two 4s go into the same subsequence? Why not?
2. Suppose you try just one subsequence, then two. How would you share the numbers out? Show `deal-rows`, then step through it.
3. Why did one row fail, and why did two rows keep the 4s apart?
4. After dealing in turn, how different can the lengths of the rows be?
5. If a value had five copies, what is the fewest rows that could work?
6. So can you find the number of rows without dealing anything?
7. With that many rows, how many places must be filled? Show `count-fits`, then step through it, and compare the two strips.
8. What does it look like when the answer is NO? Show `count-short`, then step through it.
9. The places fit. How do you know a real split exists? Go back to the last step of `deal-rows`.

## Traps

- **Counting different values.** "There are at least `k` different values, so it works." Ask how many subsequences three copies of 1 need. Let them run `trap-copies`.
- **Refusing an exact fit.** Ask what happens when the places use every number. Let them run `duplicates-exact-fit`.
- **Filling the first subsequence as far as it goes.** It takes 1, 2, 3, 4, 5 and 6 and leaves a single 4. Ask who needed those numbers. Let them run `example-1`.
- **Multiplying in 32 bits.** In C++ or Java, ask how large the count times `k` can get when the array has a million elements.

## Prerequisites

- Arrays and a single pass over them.
- A hash map that counts how often each value appears.
