## Spread minus two k

Every value can move, and each has many places to go. With `k = 2`, one value has five choices: down 2, down 1, stay, up 1 or up 2. Four values have 5 × 5 × 5 × 5 = 625 combinations, and each extra value makes that five times larger. Trying them all is hopeless for a long list.

### Only two values set the spread

The spread is the largest value minus the smallest. Any value between those two adds nothing to it. So read the list once and keep the smallest and the largest seen so far.

The picture below reads the fourth example, `[3, 10, 6, 4]`. Watch the green band: it grows only when a value lands outside it.

<figure data-figure="find-ends"></figure>

### Move the two ends toward each other

A smaller spread needs a higher smallest value and a lower largest one. Each can move by at most `k`. So the smallest gains `k`, the largest loses `k`, and the spread drops by `2k`.

Step through it on the same list, with `k = 2`. Each value gets its own row of numbers, and the coloured cells are everywhere it can land.

<figure data-figure="pull-in"></figure>

### Why nothing does better

The value 3 can't get above 5, and the value 10 can't get below 8. Whatever happens to the others, the new list holds those two, so its spread is at least 8 − 5 = 3.

The other values never get in the way. A value below 5 started at 3 or more, so adding at most 2 brings it to 5. A value above 8 started at 10 or less, so it can come down to 8 the same way. Here 4 rises to 5 and 6 stays, giving `[5, 8, 6, 5]`.

### When 2k is more than the spread

Now the two ends can move past each other, and the sum comes out negative. A spread can't be negative. The picture shows what is really going on, on `[4, 5, 6]` with `k = 3`.

<figure data-figure="ends-pass"></figure>

Every value can reach every green number. Put them all on one of those numbers and the spread is 0. So the answer is the larger of 0 and the spread minus `2k`.

### Two near misses

Taking off `k` only once forgets that the smallest value can rise too. On `[0, 3]` with `k = 1` that returns 2, but the list `[1, 2]` has a spread of 1.

Leaving out the comparison with 0 returns −4 on `[4, 5, 6]` with `k = 3`, where the answer is 0.

### Cost

We look at each of the `n` values once, so this takes O(n) time. We keep only a few numbers, so it takes O(1) space. Sorting the list would also bring the two ends out, but it takes O(n log n) time.
