## Raise the limit one number at a time

Two lists compete for the same small numbers. Give a number to the wrong list, and the other may have to use a larger one.

Think of a limit: the largest number we may use. Every number up to it is one of four kinds.

- A multiple of `divisor2` only. Only the first list can hold it.
- A multiple of `divisor1` only. Only the second list can hold it.
- A multiple of neither. Either list can hold it.
- A multiple of both. Neither list can hold it.

The first two kinds decide themselves: each goes to the one list that can hold it. The numbers either list can hold then fill the gaps. So a limit works when those numbers cover what both lists still miss.

The simplest way is to raise the limit from 1 until it works. The picture below does this for the fourth example. Watch the two numbers at the bottom: how many are missing, and how many fit either list.

<figure data-figure="sort-numbers"></figure>

It is correct, because every smaller limit was tried and fell short. But it takes as many steps as the answer, which can be about 2 billion. That is O(answer) time and O(1) space, which is too slow.

## Search for the smallest limit that passes three counts

We can test one limit without sorting the numbers. A limit works exactly when three things hold:

- The first list alone has enough numbers it can hold.
- The second list alone has enough numbers it can hold.
- The numbers that at least one list can hold are enough for both lists together.

Why are these enough? Give each list the numbers only it can hold. If only one list still misses some, it can take every number that fits either list, so its own count decides. If both still miss some, every number is in use, so the count for both together decides.

Each check is a count, and each count takes one division. Up to a limit `X`, there are `X / divisor1` multiples of `divisor1`, rounded down. The rest can go in the first list.

For the two lists together, only multiples of both divisors are lost. Those are the multiples of their least common multiple (LCM), the smallest number both divide. The picture below makes the three counts at one limit.

<figure data-figure="three-counts"></figure>

A larger limit never has fewer numbers to offer. So once a limit passes, every larger one passes too. We want the first that passes.

Keep two limits, `lo` and `hi`, with the answer always between them. Test the middle one, `mid`. If it passes, move `hi` onto it. If it fails, move `lo` to `mid + 1`. Halving a range of possible answers like this is called binary search on the answer.

The picture below runs it on the fourth example. Four limits are tested, not nine.

<figure data-figure="halve-limits"></figure>

### Why nothing is missed

A limit is crossed out for one of two reasons. It failed a count, or a smaller limit passed. The answer is neither, so it stays.

The first `hi` is twice the total needed. Each divisor is at least 2, so at most half of those numbers are lost to any count. What is left is enough for all three.

### Where a check goes missing

Each count catches something the others don't:

- Without the count for both together, the lists may claim the same number. `two-odd` then returns 1, but the answer is 3.
- Without the count for the first list, `crowded-first-list` returns 6. The first list needs five odd numbers, so the answer is 9.
- With the product in place of the LCM, `two-odd` returns 2. The product of 2 and 2 is 4, but 2 already fits neither list.

### Cost

Let S be the sum of the two counts. The search halves a range of 2S, so it tests about log S limits, at most 31. Each test is three divisions. That is O(log S) time and O(1) space.

The LCM can reach almost 10^10, and `lo + hi` can pass 2^31. Keep both in 64-bit integers.
