## Divide out digits from 9 down to 2

Many sets of digits can have the same product. We need the one set that makes the smallest number, without trying them all.

The plainest way is to count up: take `m = 1, 2, 3` and so on, and multiply the digits of each. It is correct, but `m` can pass two billion before we may stop. That is far too slow.

So build the digits from `n` instead. Each digit must divide `n`, and dividing by it leaves a smaller product to make. A natural first try takes the smallest digit that divides, again and again.

<figure data-figure="small-first"></figure>

The product is right, but those digits make 2233, and 49 is far smaller. Small digits waste places.

### Which set of digits wins

Compare every way to make 24. The picture strikes out the losers in two rounds.

<figure data-figure="ways"></figure>

Both rounds favour big digits. A bigger digit does more of the product, so fewer digits are needed. When the count is the same, a bigger digit leaves a smaller one to go in front.

So try the digits from 9 down to 2. Take each one as often as it divides what is left. Taking the best-looking choice at each step, and never undoing it, is called a greedy algorithm.

Watch the digits taken and what is left, under the row. Multiplied together, they always make 24.

<figure data-figure="from-nine"></figure>

The digits come out biggest first, so sort them before joining them into a number.

### Answers of 0, and n = 1

Digits can only bring in the primes 2, 3, 5 and 7. If `n` holds any other prime, something above 1 is left at the end. The next picture shows it on 275, which is 5 × 5 × 11.

<figure data-figure="leftover"></figure>

The answer can also be too large. For `n = 536870912` the digits are one 4 and nine 8s. That number has ten digits and passes `2^31 - 1`, so return 0. Check after adding each digit, in a type wider than 32 bits.

One input needs its own line. For `n = 1` no digit from 9 to 2 divides, so nothing is taken. The answer is 1, because `m` must be positive.

### Why the big digit is safe

A trade swaps some digits for others with the same product. Some trades shorten the number:

- 2 and 2 become 4, 2 and 3 become 6
- 2 and 4 become 8, 3 and 3 become 9

Others keep the length but put a smaller digit in front:

- 3 and 4 become 2 and 6
- 4 and 4 become 2 and 8, 4 and 6 become 3 and 8
- 3 and 6 become 2 and 9, 6 and 6 become 4 and 9

Every trade makes a smaller number, so the best answer has no trade left. Only one set of digits is like that: the one with as many 9s as fit, then as many 8s, and so on down. The digits 5 and 7 never trade, because no other digit contains those primes.

### Cost

Every digit taken at least halves what is left, so at most about 30 are taken. That is O(log n) divisions. They come out in falling order, and there are so few that sorting adds almost nothing. The digits take O(log n) space.
