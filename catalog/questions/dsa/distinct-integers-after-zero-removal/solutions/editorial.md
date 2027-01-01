## Strip every number

Deleting zeros is easy. The hard part is that different numbers can turn into the same one: 1, 10 and 100 all become 1. We must count it once.

The direct way is to do what the question says. Delete the zeros from each number from 1 to `n`, and put each result in a set. A set keeps one copy of each value, so its size is the answer.

The picture below runs this for `n` = 12. Watch what happens at 10.

<figure data-figure="every-number"></figure>

It is correct, but it visits every number. For a number `n` with `d` digits that is O(n · d) time and O(n) space. With `n` up to 10¹⁵, it would never finish.

## Count the zero-free numbers up to n

In that run, only 10 gave a repeat. That was no accident. The picture below shows why, for `n` = 35.

<figure data-figure="survivors"></figure>

Deleting a zero always makes a number smaller, so what is left is still between 1 and `n`. And a number with no zero stays as it is, so it is its own result. So the different results are exactly the **zero-free numbers** up to `n`, the ones with no zero digit.

Now we only have to count those, without listing them.

- **Fewer digits than `n`.** All of them are below `n`. Each place can hold 1 to 9, so there are 9 with one digit, 9 × 9 with two, and so on.
- **As many digits as `n`.** Walk the digits of `n` from the left. At each place, a smaller digit puts the number below `n` for good. Every later place is then free, with 9 choices each. So we add (smaller digits) × (ways to fill the rest).

A bigger digit at that place is too big and adds nothing. The same digit still matches `n`, so it is settled at the next place. Zero is not a choice, so below a digit `c` there are `c - 1` smaller ones.

The picture below counts up to 35. Watch whole rows turn blue, then part of a row, then 35 itself.

<figure data-figure="blocks"></figure>

### When n holds a zero

A zero-free number can't match a zero in `n`. Its digit there is at least 1, which puts it above `n`. So we stop at the first zero, and `n` itself is not counted. The picture below shows this on `n` = 305.

<figure data-figure="stop"></figure>

Skipping the zero and carrying on is the usual mistake. On 305 it adds 4 for the last digit and 1 for `n` itself, and gives 257 instead of 252.

### Why nothing is missed

Take a zero-free number below `n` with as many digits as `n`. There is one first place where the two differ, and its digit there is smaller. We count it at that place and no other. That leaves only `n` itself, which we add at the end if it has no zero. On `n` = 9, forgetting it gives 8 instead of 9.

Counting numbers up to a limit one place at a time, like this, is called **digit DP**. This one is simple, because a number already below `n` has the same 9 choices at every later place.

### Cost

Let `n` have `d` digits, at most 16. We visit each digit once and work out a power of 9 with up to `d` multiplications. That is O(d²) time. The digits of `n` take O(d) space.
