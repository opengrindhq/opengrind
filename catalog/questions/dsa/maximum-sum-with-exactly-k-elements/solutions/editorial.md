## Play every round

Every round changes the list, so the choices seem to depend on each other. A pick that scores well now might spoil a later round.

Trying every order of picks would settle it. But with 100 numbers and 100 rounds, there are 100 choices in each round, and far too many orders to try.

So look at one round. Taking the largest number scores the most right now. It also puts back a number one bigger, which is now the largest in the list. The best pick today sets up the best pick tomorrow.

The picture below plays four rounds this way. Watch the green number, and how each row of points is one box longer than the last.

<figure data-figure="round-by-round"></figure>

### Why no other choices do better

Call the largest starting number `M`. A round raises one number by 1. So after one round, nothing in the list is above `M + 1`. After two rounds, nothing is above `M + 2`.

That is a limit on every round, whatever you choose. Taking the largest number reaches the limit in every round, so no other choices can score more. Making the best choice now, and never going back on it, is called a greedy algorithm. It works here because of that limit.

### Cost

Each round looks through all `n` numbers, so the time is O(n · k). The copy of the list takes O(n) space. With at most 100 numbers and 100 rounds, that is only 10,000 looks.

## Add all the rounds in one sum

After the first round, we search the list for a number we already know: the one we just put back. So we need one search, for `M`. The rounds then score `M`, `M + 1`, `M + 2`, up to `M + k - 1`.

The picture below counts those points without playing the rounds. Watch the orange boxes: a second copy of them fills a rectangle.

<figure data-figure="one-sum"></figure>

So the score has two parts:

- Every round scores at least `M`, which gives `k × M`.
- The climb adds 0, 1, 2 and so on, up to `k - 1`. That is half of a rectangle with `k` rows and `k - 1` columns, or `k × (k - 1) ÷ 2`.

### Why the division is exact

One of `k` and `k - 1` is always even, so their product is even too. Multiply first, then halve. If you halve `k` first with integer division, an odd `k` loses a half. The test `duplicates` has 3 rounds, and that mistake returns 26 there, not 27.

### Near misses

**Adding the `k` largest starting numbers.** This forgets that the number put back can be picked again. On `grow-trap`, with `[5, 1, 1]` and 3 rounds, it adds 5 + 1 + 1 = 7. The rounds really score 5 + 6 + 7 = 18.

**Multiplying the largest by `k`.** This forgets the climb. On `same-max-trap`, with `[4, 4]` and 2 rounds, it returns 8, not 9.

**Climbing from 1.** The first round scores `M` itself, so the climb starts at 0. Using `k × (k + 1) ÷ 2` adds `k` points too many. One round is enough to show it: `single-round` should return 1, and this returns 2.

### Cost

One pass finds the largest number, so the time is O(n). We keep only that number, so the space is O(1). The sum takes the same time for any `k`.

A sum of numbers that rise by the same step is called an arithmetic series.
