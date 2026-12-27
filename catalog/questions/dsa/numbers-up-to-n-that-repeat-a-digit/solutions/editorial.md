## Check every number

It is easy to tell whether one number repeats a digit. The trouble is that `n` can be a billion, and the repeats follow no simple pattern: 11, 100, 101, 110, 121.

The simplest way is to check them all. Go through every number from 1 to `n`, write out its digits, and count it if some digit is there twice.

The picture below does this for `n` = 50. Each step moves on to the next number that repeats a digit.

<figure data-figure="every-number"></figure>

This is correct, because no number is skipped. But a billion numbers of up to ten digits is far too much work. The time is O(n log n), as a number up to `n` has about log n digits. The space is O(log n), for the digits of one number.

Now look at the blue numbers. In a full row from 10 on, exactly nine of the ten have no repeat. We could have known that without checking any of them.

## Count the all-different numbers and subtract

A digit can repeat in many ways: twice, three times, in any places. Having no repeat happens in one way only: each new digit is one we haven't used. That is easy to count with multiplication.

So count the numbers whose digits are all different, and subtract that from `n`. What is left must repeat a digit.

The picture below does this for `n` = 50. Watch the numbers turn blue a block at a time. The numbers never painted are the answer.

<figure data-figure="blocks"></figure>

### Fill the free places

Bigger numbers need one more fact. Suppose the first digits are fixed, and the number is already below `n`. Then the rest can be any digits we haven't used.

<figure data-figure="fill"></figure>

Each place has one choice fewer than the place before it. Multiplying choices like this counts permutations, the ways to pick items in order without using one twice.

### Walk the digits of n

Numbers with fewer digits than `n` are all below it, so count each length on its own. The first digit has 9 choices, because it can't be 0. The second has 9 too: it may be 0, but not the first digit. After that it is 8, then 7.

For numbers as long as `n`, go through the digits of `n` from the left. At each place, look only at numbers that match `n` so far:

- **A smaller unused digit** puts the number below `n` for good. Add the number of such digits × the ways to fill the rest.
- **A bigger digit** puts it above `n`. It adds nothing.
- **The digit of `n` itself** keeps the match, so go on to the next place. If that digit is used already, stop: every number that still matches has a repeat.

If the walk reaches the end, `n` itself has all different digits, so add 1. The picture runs this for `n` = 353, where the last 3 is a repeat.

<figure data-figure="places"></figure>

Counting numbers up to a limit one place at a time is called digit DP. This one needs no table, because the number of unused digits depends only on the place.

### Why the count is right

Take any number below `n` with the same length. It has one first place where it differs from `n`, and its digit there is smaller. We count it at that place and at no other. Shorter numbers are counted by length, and `n` itself is checked at the end.

Forgetting that last check is the usual slip. For `n` = 21 it returns 2, but only 11 repeats a digit. Another is walking on after a repeat. For `n` = 5252 that returns 2356 instead of 2358, because it also takes 5250 and 5251 as all different.

### Cost

`n` has at most ten digits. Each place looks at no more than nine smaller digits, so the time is O(log n). We keep at most ten used digits and a few counts, so the space is O(1).
