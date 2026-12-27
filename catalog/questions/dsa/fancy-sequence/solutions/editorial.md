## Apply each change to every stored value

One call to `add_all` or `mult_all` changes every value at once. That is the hard part: the sequence can be long, and the changes keep coming.

The plainest way is to do exactly that. Keep the values in a list, and let each change rewrite all of them. The answers are asked for modulo `10^9 + 7`, the remainder after dividing by that number. So keep only the remainder at every write, or the values grow without end.

The picture below walks the first example, one call at a time. Watch how many values each change writes.

<figure data-figure="change-all"></figure>

It is correct, because the list always holds the real values. A read or an append is one step. A change costs O(n) for `n` values. With 50,000 values and 50,000 changes, that is 2.5 billion writes, which is far too slow. The list takes O(n) space.

## Shared multiplier and addend

Every value goes through the same changes. So don't store the changes in the values. Store them once, as a rule.

Multiplying by 3 and then adding 6 turns any value `x` into `x × 3 + 6`. The next change keeps that shape:

- **Adding** `inc` gives `x × mul + (add + inc)`. Only the added part grows.
- **Multiplying** by `m` gives `x × (mul × m) + (add × m)`. Both parts are multiplied.

So two numbers, `mul` and `add`, describe every change so far. A change edits those two and touches no value.

A value appended later must not feel the earlier changes, but a read puts it through the whole rule. So we store a number that the rule turns into that value. To find it, work backwards: subtract `add`, then divide by `mul`.

The picture below runs the same calls. Watch the stored numbers: a change never tints them. Then watch what the last append stores.

<figure data-figure="one-rule"></figure>

Saving a change now and applying it only when someone reads is called lazy propagation.

The easy mistake is to store the late value as it came. The picture below shows what the last read then gives.

<figure data-figure="stored-as-given"></figure>

### When the division isn't whole

Say the rule is `× 2 + 2` and we append 5. Working backwards gives 3 ÷ 2, which is not a whole number.

We only ever need remainders, and that saves us. The picture below uses a small modulus, 11, in place of the big one.

<figure data-figure="undo-double"></figure>

Double 6 and the remainder is 1. So multiplying by 6 undoes a doubling. Half of 3 is then 3 × 6 = 18, which leaves 7. Check it: 7 × 2 = 14, which leaves 3 again.

The number that undoes a multiply is called its modular inverse. When the modulus is a prime `p`, every `m` that isn't a multiple of `p` has one: `m^(p - 2)`, by Fermat's little theorem. Our modulus is prime and `m` is at most 100, so it always exists. Fast exponentiation, which squares again and again, finds it in about 30 rounds.

The picture below runs the fourth example, where this is needed.

<figure data-figure="no-whole-half"></figure>

### Why every read is right

When a value is appended, the rule turns its stored number into exactly that value. Each later change edits the rule just as it should change the value. So the rule always gives the real value, reduced.

The read must take the remainder last, after the add. Append 1, multiply by 100 five times, then add 100. A version that skips it reads 1000000037, and the answer is 30.

### Cost

An append, an add or a read is a few sums, so O(1) time. A multiply also finds an inverse, which takes O(log p) time. The list holds one number for each append, so the space is O(n).
