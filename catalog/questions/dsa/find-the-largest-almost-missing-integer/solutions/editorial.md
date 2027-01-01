## Check one number at a time

We want a large number, but the largest one may sit in several windows. In the fourth example, 9 is the largest. Two windows hold it, so it is out.

The simplest way asks the question directly. Take one number and look for it in every window. If exactly one window holds it, it qualifies. Keep the largest that does, starting from -1.

The picture below walks the fourth example. The grid has a row for each window. Each step tints one number wherever it appears, and counts the rows that hold it.

<figure data-figure="each-number"></figure>

It is correct, because every number is checked against every window. It also reads the same windows again for each number. There are at most `n` numbers and `n` windows of `k` cells, so it takes O(n² · k) time and O(1) extra space. In Python and JavaScript, cutting out each window makes a copy, which takes O(k) space.

## Tally each window's distinct numbers

One read of a window can serve every number in it. So turn the question around: go window by window, and keep a tally of how many windows hold each number. This is counting with a hash map, which finds a number's tally in one step.

A window must add one to a number, however many copies it has. So first reduce the window to its different numbers.

In the picture below, watch the first window. It holds 4 twice, and 4 still gets one.

<figure data-figure="tally-windows"></figure>

At the end, a tally is the number of windows that hold that number. The answer is the largest number with a tally of one.

### The mistake to avoid

Skip the step that removes copies, and the tally counts copies instead of windows. The picture below runs that mistake on `nums = [5, 5, 1]` with `k = 3`.

<figure data-figure="every-copy"></figure>

### Cost

Each of up to `n` windows has `k` numbers to read, so this takes O(n · k) time. The tally holds at most `n` numbers, so it takes O(n) space. The C++ code uses ordered containers, which add a log factor.

## Read only the two ends

Neighbouring windows overlap, so most positions are in several windows. Which positions are in just one? The picture below uses the same grid. Read down each column and count the filled cells.

<figure data-figure="column-count"></figure>

When `k` is more than 1 and less than `n`, every middle position is in at least two windows. Only the first and last positions are in one. So only the numbers at the two ends can be almost missing.

An end number can still fail. If it has another copy, more than one window holds it. So count the copies of each number, then check the two ends.

<figure data-figure="check-ends"></figure>

### Why it is correct

Take an end number with a second copy. If that copy is in the middle, it is in two windows or more. If it is at the other end, the two ends are in different windows. Either way the number is out. With no second copy, its one window is the only one.

Two values of `k` need their own rule:

- **`k = n`:** one window holds the whole list, so every number qualifies. Return the largest. Here copies don't matter: `[5, 5, 1]` with `k = 3` gives 5.
- **`k = 1`:** every position is its own window. Any number with one copy qualifies, wherever it stands.

### Cost

Counting the copies reads the list once, so this takes O(n) time, whatever `k` is. The counts take O(n) space.
