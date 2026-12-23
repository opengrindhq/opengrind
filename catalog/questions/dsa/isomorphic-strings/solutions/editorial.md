## Two lookup tables

Each position gives us one pair: a letter `a` of `s`, and the letter `b` of `t` under it. One pair alone is never wrong. A pair is wrong only because of another pair, which may sit anywhere in the strings.

We could compare each pair with every earlier one. For 50,000 letters that is over a billion comparisons, or O(n²). Instead, let's write down what each letter became and look it up.

### One table is not enough

Keep a table from each letter of `s` to its partner in `t`. When a letter comes back, its partner must be the same.

The picture below runs this on `moon` and `qzzq`. Watch the last step: `n` is new, so the table has nothing to say about it. But `m` already became `q`.

<figure data-figure="one-way"></figure>

The table can answer "what did `m` become?" It can't answer "who became `q`?" without a search through every entry.

### A table for each direction

So keep a second table, from each letter of `t` back to the letter of `s` it came from. Every pair must agree with both. If either table holds a different letter, return `false`. Otherwise write the pair in both.

Here are the same two strings again. This time the second table catches the shared `q`.

<figure data-figure="two-way"></figure>

The first table still has its own job. In `aab` and `xyy`, the letter `a` becomes `x` and then meets `y`. No other letter has become `y` yet, so only the first table objects.

<figure data-figure="changed-partner"></figure>

When no pair clashes, the answer is `true`. In `look` and `pool`, `o` repeats and stands for itself. The letter `l` appears in both strings, in two separate roles: it becomes `p`, and `k` becomes `l`.

<figure data-figure="all-agree"></figure>

### Why it is correct

There are only two ways to break the rules. A letter of `s` gets two partners, or a letter of `t` comes from two letters. The first table catches one and the second catches the other, at the first pair that breaks a rule. If neither ever objects, the first table is the renaming we need.

Don't merge the two tables into one. On `abc` and `bcd`, a shared table records `b` as the partner of `a`, then sees `b` become `c` and reports a clash. The right answer is `true`.

Comparing letter counts is not enough either. `aab` and `xyy` both have counts of two and one, yet the answer is `false`.

### Cost

Each position takes two lookups and at most two writes, so the time is O(n). Each table holds at most one entry per different character. ASCII has 128 of them, so the space is O(1), however long the strings are.
