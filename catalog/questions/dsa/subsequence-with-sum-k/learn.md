## Pattern

Subset sum, a kind of dynamic programming. Take in one number at a time, and keep a mark for every sum from 0 to `k` that the numbers so far can make.

## Key insight

Only the sum of a group matters, not which numbers made it. So one mark for each sum covers every group that makes it. A new number `x` leaves each mark where it is, or moves it right by `x`.

## Questions that lead there

1. Show `question`. Can you find a group that makes `k`?
2. How would you try every group? Show `every-group`, then step through it. What does one more number do to the columns?
3. In the first example, 2 + 8 and 3 + 7 both make 10. If another number came next, would it matter which group you had?
4. So what is worth remembering about the numbers so far? How many sums from 0 to `k` can there be?
5. With no numbers at all, which sum can you make?
6. A new number arrives. What happens to the marks if you skip it, and if you keep it? Show `rows`, then step through it.
7. Why is it safe to drop a sum that is past `k`?
8. Each row reads only the one above. If you keep a single row, in which order should you visit the boxes? Let them guess, then step through `down`.
9. What goes wrong in the other order? Show `up`, and stop at the step where the last box turns red.
10. How many boxes does each number visit, and how does that compare with trying every group?

## Traps

- **Keeping the biggest number that fits.** Ask whether that number can block a better group. Let them run `greedy-trap`, then step through the picture that keeps the biggest number first.
- **Using a number twice.** Ask which number marked the box they just read. Let them run `reuse-trap`.
- **Missing a number that is a group on its own.** Ask whether the loop reaches `s = x`. Let them run `single-hit`.
- **Leaving box 0 empty at the start.** Ask what the first number can be added to. Let them run `single-hit`.

## Prerequisites

- Arrays and nested loops.
- Using a sum as a position in an array.
- What a subsequence is, and that a single number counts as one.
