## Collect signed terms, then add them up

You can't always apply an operator when you reach it. In `9 * 8 / 7 + 6 - 5 * 4 / 3 + 2 - 1`, the 5 looks ready to be subtracted. But the `*` after it claims the 5 first.

The picture below shows what goes wrong without that care. It keeps one value and applies all four operators from left to right. Watch the 5: it is subtracted too soon, and the run ends on 15. The answer is 11.

<figure data-figure="left-to-right"></figure>

So cut the expression at every `+` and `-`. Each piece between the cuts is a term, such as `5 * 4 / 3`. The answer is the sum of the terms, each with the sign in front of it.

A `*` or `/` only ever changes the term it stands in. Once a `+` or `-` starts a new term, nothing can reach the old one. So one pass is enough, with three values:

- **`total`** is the sum of the terms that are finished.
- **`current`** is the open term, the one that can still change.
- **`sign`** is the sign in front of the open term, 1 or -1.

A `*` or `/` changes `current`. A `+` or `-` puts `sign * current` into `total`, and the next number becomes the new `current` with its own sign.

The picture below runs `n = 9`. Watch the 5 again: it opens a term, takes the `*` and the `/`, and only then is it subtracted.

<figure data-figure="total-and-term"></figure>

### Why it is correct

A term goes into the total only at the `+` or `-` that ends it. By then, every `*` and `/` that belongs to it has been applied, from left to right. No later operator belongs to it, so adding it early gives the same sum as adding it at the end.

### Two traps

**Putting the minus inside the term.** It is tempting to start the term as -5 and drop `sign`. Then the division is `-20 / 3`, which rounds down to -7. The expression divides 20 by 3, gets 6, and subtracts that. For `n = 9` this mistake returns 10, not 11. It shows in Python and JavaScript, where this code rounds down. In C++ and Java, `/` on integers drops the fraction, so -20 / 3 is -6 there.

**The last term.** When the numbers run out, one term is still open. The answer is `total + sign * current`, not `total`. For `n = 3` there is only one term, so returning `total` gives 0 and not 6.

### Cost

Each number is read once and takes a fixed amount of work, so this is O(n) time. Only a few values are kept, however large `n` is, so it is O(1) space.
