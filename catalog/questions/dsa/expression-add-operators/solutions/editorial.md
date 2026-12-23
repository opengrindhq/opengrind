## Evaluate every expression in full

One sign tells you nothing about whether you are on course. A times placed later can still change what came before it. So the simplest way is to try everything.

Each gap between two digits has four choices: nothing, plus, minus or times. Write out every combination, work out its value, and keep the ones that equal the target. Skip any expression where a number such as `05` starts with a zero.

The picture below runs the first example, `num = "12"` with target 3. It has one gap, so there are four expressions.

<figure data-figure="every-expression"></figure>

Nothing is missed, because every combination is tried. A string of `n` digits has `n - 1` gaps, so there are 4^(n-1) expressions. Each takes O(n) time to build and evaluate, so the total is O(n · 4^(n-1)). Beyond the answer, only one expression is held at a time, which is O(n) space.

Ten digits make 262,144 expressions. Much of the work is repeated: `2+3+4`, `2+3-4` and `2+3*4` all work out what `2+3` comes to, from the start.

## Build left to right, track the last term

Work out `2+3` once, then go on from its total. For a plus or a minus, that is easy: add the next number or take it away.

A times is the hard part. `2+3` is 5, but `2+3*4` is not 5 × 4. The times comes first, so it reaches only the 3.

So split the total in two: the last term, and the rest. A term is a number, or a run of numbers joined by times. It carries the minus in front of it, if there is one. **A times changes only the last term.** Take that term out of the total, multiply it, and put it back.

The picture below shows every times the search meets on the second example, `num = "234"` with target 14. Watch the last term when it follows a minus, and when it is already a product.

<figure data-figure="last-term"></figure>

In code, that is `value - last + last * operand`. The new last term is `last * operand`, because another times would multiply all of it.

Now the search. It takes the next number in every possible length, and puts a plus, a minus and a times before it. The first number has no sign. Each choice goes on from the new total and the new last term. When no digit is left, the total is compared with the target. Trying one choice, then coming back to try the next, is called backtracking.

In the picture below, each row is one beginning. Its total is worked out once and serves the plus, the minus and the times.

<figure data-figure="search"></figure>

### Why nothing is missed

Every expression has exactly one first number, then one sign and one number after another. The search tries every length and every sign at each point, so it builds each expression once. The total it carries always equals the value of the expression so far, so the final comparison is right.

### Numbers that start with zero

The picture below runs the third example, `num = "00"` with target 0.

<figure data-figure="zeros"></figure>

A zero is taken alone, and then the loop stops. Without that check, `num = "105"` with target 5 would also return `1*05`, which is not allowed.

### Cost

There are still up to 4^(n-1) expressions, and each takes O(n) time to write out. So the time is O(n · 4^(n-1)) again: every expression may be an answer. What we save is evaluating: each step now does a few sums, however long the expression is.

The recursion is at most `n` calls deep, and each call holds its own copy of the expression so far. That is O(n²) space beyond the answer. It is tiny here, since `n` is at most 10.

Use a 64-bit integer for the totals. Ten nines joined, or a product of large numbers, go past 32 bits even though the target fits.
