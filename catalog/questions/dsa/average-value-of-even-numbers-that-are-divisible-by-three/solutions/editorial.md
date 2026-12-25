## One pass with a total and a count

There are two easy ways to go wrong here. You can average a number that passes only one of the two tests, or you can divide by zero when no number qualifies.

The plain way takes three steps. Go through the list and test each number twice: is it even, and is it divisible by 3? Copy the numbers that qualify into a second list. Then add that list up and divide by its length. For `n` numbers this reads the list once and the copy once, so it is already fast. Its only waste is the copy, which can be as long as the list itself.

### One test instead of two

The two tests can be one. The picture below puts the numbers 1 to 18 in a grid, six to a row, and looks up each number of `nums = [6, 9, 18, 4]`. Watch which column the numbers that qualify land in.

<figure data-figure="six-wide"></figure>

An even number that is also divisible by 3 is exactly a number divisible by 6. So we ask one question: is the remainder zero after dividing by 6? This saves a test per number, not a whole pass.

### Two numbers are enough

An average needs only a total and a count, never the numbers themselves. So we drop the second list and keep those two as we go. The picture below runs this on `nums = [5, 30, 6, 24, 18]`. Watch how the total and the count always change together.

<figure data-figure="one-pass"></figure>

The exact average is 19.5, and the answer is 19. Rounding up would give 20. Every total here is positive, so whole-number division rounds down as we need.

### Why it's correct

Going down one row of the grid adds 6. That is an even number and it is divisible by 3, so neither test changes its result. The first row therefore settles every later row. In it, only 6 passes both tests, so only the last column ever qualifies.

Each number that qualifies is added once and counted once, repeats included. So the total divided by the count is their average. If the count is still zero, no number qualified, and we return 0 before dividing.

Checking just one test looks fine on many lists. The picture below checks only divisibility by 3, on `nums = [3, 9, 15, 21, 27]`.

<figure data-figure="forgets-even"></figure>

It returns 15, but the answer is 0. Checking only for even numbers fails the same way. On `nums = [2, 4, 8, 10, 14, 16, 20]` it returns 10, and again the answer is 0.

### Cost

Each of the `n` numbers gets one test and at most one addition, so the time is O(n). We must read every number, so nothing can be faster than that. The total and the count are two integers, however long the list is, so the extra space is O(1).
