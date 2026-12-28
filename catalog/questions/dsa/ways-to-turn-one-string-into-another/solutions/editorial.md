## Count the moves one at a time

One move is easy to follow. But each move has `n - 1` choices, so the sequences soon become too many to list. We need to count them in groups.

A move only changes where the circle of letters begins. The strings you can get this way are the rotations of `s`. Number each rotation by the place in `s` where it begins, so `s` itself is rotation 0, the start.

The picture below shows every move for `s = "abab"`. Watch what each row has in common, then each column.

<figure data-figure="one-move"></figure>

So a move goes to any rotation except the one you are on. Next, which rotations may we finish on? Write `s` twice in a row. Every rotation is inside, so search there for `t`.

<figure data-figure="places"></figure>

If `t` is not found, the answer is 0. If it is, it comes back every `period` places, where `period` is the smallest shift that leaves `s` unchanged. So `copies = n / period` rotations read `t`.

Now count the ways to stand on each rotation, one move at a time. The rotations other than the start are all alike, so they always share one count. Two numbers are enough: `start`, and `other` for any one of the rest.

- The new `start` is `(n - 1) × other`.
- The new `other` is `start + (n - 2) × other`.

The picture below makes five moves on `abab`, with `t = "abab"` too.

<figure data-figure="count-moves"></figure>

Work out both new numbers before replacing the old ones. Changing `start` first spoils the sum for `other`, and `two-letters-return` catches it.

At the end, add up the rotations that read `t`. When `s` equals `t`, one of them is the start.

This takes O(k) time after the search. With `k` up to 10¹⁵, that is far too slow.

## Find the rotations, then count with powers

Look at the two numbers again. They are 0 and 1, then 3 and 2, then 6 and 7. They are always one apart. The picture below shows why.

<figure data-figure="lead"></figure>

Both sums share every part except one. The start takes in one ordinary count, where the other rotation takes in the start's. So whichever was ahead is now behind. After an even number of moves the start is one ahead. After an odd number it is one behind.

We know the total too. Each move has `n - 1` choices, so there are `(n - 1)^k` sequences. A known total and a known difference give both counts, with no walk through the moves.

<figure data-figure="equal-shares"></figure>

In the code, `sign` is 1 for an even `k` and -1 for an odd one:

- `other = ((n - 1)^k - sign) / n`
- `back = ((n - 1)^k + (n - 1) × sign) / n`, the count for the start

If `s` equals `t`, the answer is `back` plus `copies - 1` times `other`. If not, it is `copies` times `other`.

### Two details in the arithmetic

**The power.** Multiplying `k` times would be as slow as before. Square instead: 3 becomes 3², then 3⁴, and 3⁵ is 3⁴ × 3. Each squaring doubles the exponent, so 10¹⁵ takes about 50 rounds. This is fast exponentiation.

**The division.** We keep only the remainder of the power, and a remainder need not divide evenly by `n`. So multiply by the modular inverse of `n`, the number that gives remainder 1 when multiplied by `n`. The modulus is prime, so that number is `n^(MOD - 2)`. Plain division fails on `random-twelve`.

### The trap

It is tempting to count every rotation that reads `t` as an ordinary one. On `same-start-trap`, `abab` to `abab` in two moves, that gives 2 + 2 = 4. But the start has 3 ways, so the answer is 5.

### Cost

Searching the doubled string takes O(n) time with a linear search such as KMP, and the power takes O(log k). So the time is O(n + log k). The doubled string takes O(n) space.
