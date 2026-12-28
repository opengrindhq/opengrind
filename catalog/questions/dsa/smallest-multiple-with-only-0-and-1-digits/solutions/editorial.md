## Try every number in order

We don't know how long the answer is. For `n = 6` it has 4 digits, but for `n = 9999` it has 36. So we can't pick a length and fill it in.

The direct way tries the numbers made of 0s and 1s from the smallest up: 1, 10, 11, 100, 101 and so on. Counting in binary lists them in exactly this order. Divide each one by `n` and look at what is left over, the **remainder**. When it is 0, `n` divides the number, and no smaller one worked.

The picture below does this for `n = 6`. Each number goes in the column of its remainder. Watch how often a column gets a second number.

<figure data-figure="every-number"></figure>

Each extra digit doubles how many numbers there are. If the answer has `L` digits, we may try almost 2^L of them, and dividing one takes up to `L` steps. That is O(L × 2^L) time. For `n = 9999` it means about 69 billion numbers. Only the current number is stored, so the space is O(L).

## Search the remainders level by level

Fourteen numbers went into the picture above, but there were only six columns. Do we need the second number in a column? Take 10 and 100, which both leave 4.

<figure data-figure="same-remainder"></figure>

Adding a digit `d` turns a number into ten times itself plus `d`. The whole multiples of 6 inside it stay multiples of 6, so only the 4 matters. The new remainder is `(10 * r + d) % n`.

So 10 and 100 keep equal remainders, whatever digits we add to both. If some digits turn 100 into a multiple of 6, the same digits turn 10 into a smaller one. **Only the first number to reach each remainder is worth keeping.**

That leaves at most `n` numbers to extend. Keep them in a queue. Take the front one, add 0, then add 1, and put each result with a new remainder at the back. The picture below runs this for `n = 6`. Each cross removes a number and everything that would grow from it.

<figure data-figure="search"></figure>

Going through all the short numbers before any longer one is called breadth-first search (BFS). Here it walks over remainders.

### Read the answer back

The numbers in the boxes are drawn only for us. The code never builds them, because copying a long string for every remainder wastes memory. For each remainder it stores the last digit added and the remainder it was added to. The links lead from 0 back to the start.

<figure data-figure="read-back"></figure>

### Why it is the smallest

The queue holds its numbers in increasing order. Adding 0 before 1 keeps that order for the longer numbers too. So the first number to reach a remainder is the smallest one with that remainder. For remainder 0, that number is the answer.

An answer always exists. Among the numbers 1, 11, 111 and so on, two must share a remainder. Their difference is a multiple of `n`, and it is a row of 1s followed by 0s.

### Where near misses go wrong

**Extending the newest number first.** This is depth-first search. It also finds a multiple, but not the smallest. The picture below runs it on the test `twelve-trap`.

<figure data-figure="deep-first"></figure>

**Adding 1 before 0.** The length still comes out right, but numbers of one length are no longer in order. On `max-prime` this returns a larger number with the same 17 digits.

**Starting at remainder 1 when `n` is 1.** The number 1 leaves 0 there, so the start must be `1 % n`. Without it, `example-3` returns 10.

### Cost

Each remainder enters the queue at most once, and we add two digits to it. There are `n` remainders, so the time is O(n). The queue, the digits and the links hold at most one entry for each remainder, so the space is O(n).
