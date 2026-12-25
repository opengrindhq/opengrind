## Peel off one number at a time

There are many ways to split `n` into deci-binary numbers, and we want the shortest list. It isn't clear which number to take first.

So take as much as we can at once. A deci-binary number can hold a 1 in every place. In each round, subtract 1 from every digit that isn't 0 yet. Those 1s form one number of the sum. Stop when nothing is left.

The picture below does this on `3052`. Watch the grid: each round adds one row, and each row is one number.

<figure data-figure="peel"></figure>

A digit `d` gives a 1 in exactly `d` rounds, then only 0s. So the rows add up to `n`.

Each round reads the whole string, and there are at most nine rounds. With `d` as the largest digit, the time is O(n × d). The digits left take O(n) space.

### The trap

It's tempting to stop when the first digit is used up. The picture below shows what that leaves behind.

<figure data-figure="stop-early"></figure>

A later digit can be bigger than the first. On `1000007000` this version returns 1, but the answer is 7.

## Take the largest digit

The rounds end when the largest digit runs out. So we can read the answer without doing any rounds.

A deci-binary number adds at most 1 to a place. So a digit `d` needs at least `d` numbers. But those same numbers also have room for a 1 in every other place. A smaller digit fits into numbers we already have.

The picture below reads `3052` one digit at a time. Each column gets as many 1s as its digit. Green marks a 1 that needs a new number. Blue marks a 1 in a number we already have, and grey marks a 0.

<figure data-figure="scan"></figure>

There is one green cell in each used row, so counting the green cells counts the numbers. A digit adds green cells only when it beats `best`, the largest digit so far.

### Why it's correct

**Fewer can't work.** Suppose we use `k` numbers, and `k` is less than the largest digit. Then `k` is at most 8, so no place adds up to more than 8 and nothing carries over. Each digit of the sum is at most `k`, so the largest digit is never reached.

**That many is enough.** The rounds above build exactly that many numbers.

### The traps

**Adding up the digits.** On `514` that gives 10, but the answer is 5. One number can put a 1 in several places at once.

**Counting how often the largest digit appears.** `12345678901234567890` has two 9s, but it needs nine numbers, not two.

### Cost

We read each digit once, so the time is O(n). We keep only `best`, so the space is O(1). Read `n` as a string: 100,000 digits don't fit in an ordinary integer.
