## Pattern

Dynamic programming over a list, with one count for each sum a chosen group can reach.

## Key insight

Pick the group that adds up to k first, then count the subsequences that hold it. Every number outside the group can be in the subsequence or not, so it doubles the count.

## Questions that lead there

1. Show `question`. Why is the power of the whole list 2?
2. What is the power of the subsequence that holds only the 2? And of the empty one?
3. How would you get the answer with no cleverness at all? Show `every-column`, then step through it.
4. Read the green boxes across. Why is the 2 found in four subsequences, and the pair of 1s in only two?
5. Take any group. How many subsequences hold it, if there are n numbers and the group uses some of them?
6. Look at one number. Where can it be: in the group, in the subsequence only, or in neither? Which of these change the group's sum?
7. What do you need to remember about the group before the next number comes?
8. So how does the count for a sum s change when x comes? Show `sums-table`, then step through it.
9. What happens to every box when x is bigger than k?
10. Can one row do the work of the whole grid? Show `low-first`, then step through it. How can a single 1 add up to 2?
11. Which order fixes that, and why?

## Traps

- **Skipping numbers bigger than k.** Ask: "Can the 5 still be in a subsequence that holds the 2?" Let them run `oversized-partner`.
- **Going from low sums to high.** Ask which count the box is reading: before this number, or after it? Let them run `example-4`.
- **Counting only the groups.** A group is found once in every subsequence that holds it. Let them run `example-1`.
- **Leaving small sums alone.** When the inner loop stops at x, the boxes below x never double. Let them run `example-3`.
- **Treating equal numbers as one.** Positions are what count. Let them run `example-2`.
- **Taking the remainder only at the end.** Ask how big the counts get with 60 ones. A 64-bit integer overflows. Let them run `sixty-ones`.

## Prerequisites

- Subsequences: leaving out elements and keeping the order.
- Counting choices: two options for each of m numbers make 2 to the power of m.
- Working modulo a number while adding and multiplying.
