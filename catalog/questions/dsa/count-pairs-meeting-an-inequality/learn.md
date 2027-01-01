## Pattern

Walk from left to right and count by value: each position asks how many earlier gaps are at or below one limit, and a Fenwick tree keeps that count quick to read and to change.

## Key insight

Each position has one number, its gap: `nums1` minus `nums2`. With the later gap moved across, a pair counts when the earlier gap is at most the later gap plus `diff`. So each position has one limit, and its pairs are the earlier gaps at or below it.

## Questions that lead there

1. Show `question`. Put the first and last positions into the inequality. Why does this pair count?
2. How would you find the total with no cleverness? Show `every-pair`, then step through it. How many pairs is that for 100,000 positions?
3. Position 0 is used in four pairs. Which number did we work out again and again? Let's call it the gap.
4. Write the inequality with the two gaps. Can you move the later one, so one side depends on `j` alone?
5. Show `one-limit`, then step through it. At the last step, why does the gap equal to the limit count?
6. If you kept the earlier gaps sorted, where would the ones that count be? Show `keep-in-order`, then step through it.
7. The search is quick. What is slow about the insert, and on which gaps is it worst?
8. Do we need the gaps themselves, or only how many are at most a limit? How many different gaps are possible?
9. Show `blocks` up to the positions each block counts. How many positions does block 6 count, and why?
10. Which blocks add up to every gap up to 2? Now show the blocks one read adds up.
11. Then gap 1 is stored. Which blocks must go up? Now show them.
12. Show `count-with-blocks`, then step through it. Block 6 is read and then raised. What goes wrong in the other order?
13. Gaps can be negative. What would you add so that the smallest lands at position 1?

## Traps

- **Dropping the pairs exactly on the limit.** Ask: "When the two sides are equal, does the pair count?" Let them run `exact-bound-trap`.
- **Storing a gap before reading.** Ask which positions should be stored when the count for the later one is read. Let them run `all-equal-pairs`: each position is paired with itself.
- **Sorting all the gaps first.** That forgets which position came first. Let them run `repeated-values`.
- **Letting the limit pass the last position.** Ask for the largest possible gap plus the largest diff. Let them run `extreme-values`.
- **Counting in 32 bits.** In C++ or Java, let them run `all-qualify-large`: about 5 billion pairs.

## Prerequisites

- Binary search over a sorted list.
- Prefix sums, and counting with an array indexed by value.
- Writing a small number as a sum of powers of two.
