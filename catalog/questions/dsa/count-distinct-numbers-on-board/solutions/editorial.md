## Simulate the board

One number can write several others, and each of those can write more. So the board seems to need watching day by day.

The simplest way is to do just that. Keep the numbers on the board, and a waiting list of the numbers not checked yet. Take one number `x` off the list and divide it by every `i` from 1 to `n`. Each `i` that leaves remainder 1 belongs on the board. If it is new, it joins the waiting list too.

We don't need to count days. A number writes the same numbers every day, so checking it once is enough. The order of the checks doesn't change what ends up on the board either.

The picture below runs this on the second example, where `n` is 9. Watch the row of remainders, and which numbers are new.

<figure data-figure="check-all"></figure>

It is correct, because every number that reaches the board is checked against every `i`. When the list is empty, nothing new can appear.

There are at most `n` numbers on the board, and each needs `n` divisions. That is O(n²) time, and O(n) space for the board and the list. Most of those divisions find nothing new.

## Follow one chain down

Look again at the first steps of that run. 9 wrote 8, and 8 wrote 7. Then 7 wrote 6, and 6 wrote 5. Each number wrote the one just below it.

That is no accident. Divide `x` by `x - 1`. It fits once, and 1 is left over. So `x % (x - 1)` is 1 for every `x` of 3 or more.

One new number from each `x` is therefore enough. Start at `n` and keep stepping down by one. The picture below follows that chain on the same example.

<figure data-figure="chain"></figure>

### Why it stops at 2

For `x = 2`, the number below is 1. But 2 divided by 1 leaves 0, and so does every other number. So no number ever writes 1. Stepping on to 1 would give 4 for the first example, where the answer is 3.

No number above `n` appears either, because `i` goes up to `n` only. So the chain meets every number the board can hold, and misses none.

This takes one step for each number, so it is O(n) time. It keeps two or three integers, which is O(1) space.

## Count the chain without walking it

We know where the chain starts and where it ends. It passes through every number from 2 up to `n`. That is `n - 1` numbers, so we can return `n - 1` without a loop.

### The one exception

When `n` is 1, the board starts with 1 on it. That 1 was never written by another number. It was there from the start, and it stays. The board holds one number, so the answer is 1, but `n - 1` gives 0. This case needs its own line.

When `n` is 2, the board holds only the 2, and `n - 1` is already right.

### Cost

One comparison and one subtraction take the same time for any `n`. So this is O(1) time and O(1) space.
