## Fill the number from its ends

You may use any of the digits, in any order. That leaves far too many numbers to try.

The brute force builds every arrangement of every choice of digits. It keeps the largest one that reads the same both ways and doesn't start with 0. Ten different digits already give almost ten million arrangements, and `num` can hold 100,000 digits. So instead, ask what makes one palindrome larger than another.

<figure data-figure="compare"></figure>

That gives two rules. A longer number always wins, so every pair that can go in should. At the same length, the first digits decide, so larger pairs go outside.

One place is different. The middle faces no other digit, so it can hold a **spare**: a copy left over when a digit has an odd count.

The order of the digits in `num` never matters, only how many copies there are. So first count the copies in one pass.

<figure data-figure="tally"></figure>

Now build the left half from 9 down, one copy from each pair. Watch each place take its colour from the count it came from.

<figure data-figure="fill"></figure>

### When zeros may go in

Zeros make the number longer, like any other pair. But the number may not start with 0. So pairs of zeros go in only when another digit already stands in front of them.

If no digit from 1 to 9 has a pair, the left half stays empty. The picture below shows that case, on `1000`.

<figure data-figure="zeros-alone"></figure>

If nothing has a spare either, every digit is a zero, as in `0000`. Then the answer is a single `0`.

### Why nothing larger exists

If the answer has two digits or more, its first digit needs an equal one at the end. That digit can't be 0, so some digit from 1 to 9 must have a pair. Without one, a single digit is the best we can do.

With one, we use every pair and fill the middle whenever a spare exists. No palindrome from these digits is longer. Among those of the same length, each place from the outside in holds the largest digit still available. Changing any place would make the number smaller.

### Mistakes that look right

**Treating zeros like any other digit.** On `2001`, only the zeros have a pair, so they end up in front.

<figure data-figure="zeros-in-front"></figure>

**Putting the largest digit in the middle, spare or not.** On `7733`, both copies of 7 are already used.

<figure data-figure="no-spare"></figure>

### Cost

Counting reads each digit once, and building writes at most `n` digits. That is O(n) time. The ten counts take a fixed amount of space, and the answer takes O(n).
