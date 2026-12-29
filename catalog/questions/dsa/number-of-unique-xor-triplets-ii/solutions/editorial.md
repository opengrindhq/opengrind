## Check every triplet

A list of 500 numbers has about 21 million triplets. Yet many of them give the same result, and we only want to know how many different results there are.

XOR compares two numbers bit by bit and writes a 1 where they differ. So a number XORed with itself is 0, and XOR with 0 changes nothing. The order of the numbers doesn't matter either.

The simplest way is three nested loops. Each loop starts where the one outside it stands, so a position can repeat. Every result goes into a set, which keeps one copy of each value.

The picture below runs this on `[4, 4, 9]`. Watch which numbers cancel.

<figure data-figure="every-triplet"></figure>

Ten triplets gave two results. In each one, two equal numbers cancelled and the third was left alone.

It is easy to start each loop one place later, as if the three positions had to differ. The picture below runs that version on `[1, 2, 4]`. It misses 1, 2 and 4.

<figure data-figure="skipped"></figure>

The correct loops do O(n³) work, about 21 million steps for 500 numbers. The set holds at most 2,048 values, as we'll see next. We need a way to stop working out the same result again and again.

## Pairs of distinct values

Two facts remove the repeated work.

**A repeated number adds nothing.** A position can already be used up to three times. So a second copy of a number gives no result that the first copy couldn't. The triplets are any three values from the set of different numbers, in any order.

**The third number sees only the XOR of the first two.** Take 1 and 2, which give 3. Take 4 and 7, which also give 3. Whatever third number follows, both pairs end at the same result. So we need each pair value once, and it doesn't matter which pair made it.

The picture below builds the pair values for `[7, 1, 8, 2, 4, 1]`. Watch the third step, where 4 ^ 7 repeats the value of 1 ^ 2.

<figure data-figure="same-xor"></figure>

Twenty-five cells hold only eight values. Now XOR each of those eight with each number. The picture below does that, one pair value at a time.

<figure data-figure="third-number"></figure>

The answer is 8: the five numbers themselves, and 11, 13 and 14.

### Why nothing is missed

Take any triplet, and call its numbers a, b and c. The first loop puts a ^ b in the pair set. The second loop XORs that value with c, so the triplet's result is found. Nothing extra gets in either, because every value in the second table comes from three real numbers.

The pair set must include 0, from a number paired with itself. If we only pair different numbers, `[7]` has no pairs at all and the count is 0. The answer is 1, from 7 ^ 7 ^ 7.

### Cost

Every number is at most 1,500, so it fits in 11 bits. XOR never sets a bit higher than those, so every result is below 2,048. Call that limit M. It is why the pair set stays small, however many pairs there are.

The first table has at most 500 × 500 = 250,000 cells. The second has at most 2,048 × 500, about a million. That is O(n² + M·n) time, far below 21 million steps. A tiny list like the one above gains nothing. The saving comes when many pairs share few values. The sets take O(n + M) space.

Because M is so small, the code can also use an array of 2,048 true-or-false flags in place of each set. Its size must be 2,048 and not 1,501: 1,024 ^ 1,023 is 2,047, larger than either number.
