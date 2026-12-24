## Pattern

A fixed-size sliding window: a block of `k` numbers that moves along a list, with a running total updated at its two ends.

## Key insight

Neighbouring blocks share all but two numbers. When the block moves one place, add the one that enters and take off the one that leaves. The total is right again after constant work, so one pass compares every block.

## Questions that lead there

1. Show `question`. How many blocks of `k` numbers does this list have?
2. Every average here is a total divided by the same `k`. So what is enough to compare?
3. How would you find the best total with no cleverness at all? Show `every-block`, then step through it.
4. What do the orange cells mean? How many numbers in each row are really new?
5. Put blocks 0 and 1 side by side. Which number is only in the first? Which is only in the second?
6. You already have the total of block 0. How do you get the total of block 1 without adding it up again?
7. Show `slide`, then step through it. At each step, ask for the new total before moving on.
8. What happens to the total when a negative number leaves?
9. Which number has to enter for the last block to be compared? Where must the loop stop?

## Traps

- **Nothing leaves.** Show the never-drops picture and ask what the red cells are doing in the total. Let them run `grows-trap`.
- **The last block is skipped.** Ask which block is the last one, and whether the loop reaches it. Let them run `best-at-end-trap`.
- **The best total starts at 0.** Ask what happens when every block sums to less than 0. Let them run `all-negative`.
- **Whole-number division.** In C++ and Java, dividing two integers drops the fraction. Ask what 11 / 2 gives. Let them run `best-at-end-trap`.

## Prerequisites

- Lists, and positions counted from zero.
- Keeping a running total in a loop.
