## Try every first piece

Where should the first cut go? In `2357`, the first piece can be 2, 23 or 2357, and all three are prime. Nothing tells us which one leads to a finished cut, so try them all.

Say the first piece is 2. Then 357 is left, and we need the ways to cut that. It is the same question on fewer digits, so a function can call itself. When no digits are left, the cut is finished, and that counts as 1 way. A piece that starts with 0 is never tried.

The picture below runs this on the first example. Each line is a first piece that is prime. Watch the two orange boxes near the end.

<figure data-figure="calls"></figure>

Every prime first piece is tried, so no cut is missed. Two cuts that start differently are different, so the counts add up.

But the cuts `2, 3` and `23` both leave the digits from position 2. That rest is counted twice. On `373737373737` the recursion tests 1,687 pieces, though there are only 78 ways to choose where a piece starts and ends.

With n digits there are up to 2ⁿ pieces to test. Testing one tries divisors up to its square root, at most 10^(n/2). So the time is at most O(2ⁿ × 10^(n/2)). The calls go at most n deep, which is O(n) space.

## Build each count from the last piece

Two different starts can leave the same rest, so we want to count each part of the string only once. Look at the other end of a cut: its last piece.

Every cut has exactly one last piece. Take it away, and what is left is a cut of the digits before it. The picture below groups the three cuts of `2357` that way.

<figure data-figure="last-piece"></figure>

So the count for the first k digits is a sum. For each last piece that is prime, add the count for the digits before it. Keep these counts in a list, `ways`, where `ways[k]` is for the first k digits. `ways[0]` is 1, because there is one way to cut nothing.

Filling the list from the front means every count we read is already finished. Building answers from smaller saved answers like this is called dynamic programming.

The picture below runs it on `1013`, which has a zero and a 1 to rule out. Each possible last piece stands right under the box it would add. Watch what happens when 13 is prime, but the box over it holds 0.

<figure data-figure="boxes"></figure>

### Why it's correct

Each cut is counted once, under its own last piece. None is missed, because every start for the last piece is tried.

Two checks keep wrong pieces out:

- **The leading zero.** Code that turns `07` into a number gets 7, which is prime. On `307` that gives 2 ways, but the answer is 1. So check the first digit before converting.
- **The number 1.** It has no divisor to find, so a loop that only looks for divisors calls it prime. On `1197` that gives 4 ways, but the answer is 1.

### Cost

A string of n digits has n(n + 1)/2 pieces, and each is tested once. For 12 digits that is 78 tests.

A prime test tries divisors up to the square root of the piece. For 12 digits that is at most a million, and skipping even divisors halves it. So the time is at most O(n² × 10^(n/2)), and nearly all of it goes on the few longest pieces. The list holds n + 1 counts, which is O(n) space.

A 12-digit piece does not fit in 32 bits. Use a 64-bit number for it in C++ and Java.
