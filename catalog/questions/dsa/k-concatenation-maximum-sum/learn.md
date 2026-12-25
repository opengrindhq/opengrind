## Pattern

Kadane's algorithm on a list that repeats: walk two copies, then add the middle copies with one multiplication.

## Key insight

Every whole middle copy adds the same amount, the total of one copy. If that total is zero or less, drop the middle copies, and two copies are enough. If it is above zero, take all `k - 2` of them, with the best suffix of the first copy and the best prefix of the last.

## Questions that lead there

1. Show `question`. May a block run from the first copy into the second?
2. How would you find the largest sum with no cleverness at all? Show `every-block`, then step through it. Which blocks are the orange cells?
3. How long can the long list get at the limits?
4. Two blocks end at the same value. Which one is worth keeping, and what if its sum falls below zero? Show `every-copy`, then step through it.
5. Look down each column of sums. How does each row differ from the one above, and why?
6. Take a block that touches three copies. What does its middle copy add? Show `drop-middle` one stage at a time.
7. So when are two copies enough?
8. What changes when one copy's total is above zero? How many middle copies does the block want?
9. Which part of the first copy does it take, and which part of the last? Show `add-middle`, then step through it.
10. What goes wrong if we always stop at two copies? Show `stops-early`, then step through it.

## Traps

- **Stopping at two copies.** Ask: "With a total above zero, what does a third copy add?" Let them run `two-copies-trap`.
- **Forgetting the empty block.** Ask: "Can the answer ever be below 0?" Let them run `single-negative`.
- **Walking two copies when there is only one.** Ask how many copies there are to read. Let them run `single-value`.
- **Counting every copy as a middle copy.** Ask which copies are already counted by the suffix and the prefix. Let them run `middle-copies-trap`.
- **Forgetting the modulo.** Ask how large the sum can get before it. Let them run `overflow-mod`.

## Prerequisites

- One pass over a list with a running sum. Maximum Subarray is good practice first.
- Prefix sums, and taking the largest one.
- The modulo of a large number.
