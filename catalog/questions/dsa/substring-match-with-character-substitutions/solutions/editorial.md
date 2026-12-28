## Try every start with a set of pairs

One `sub` can turn into many strings. Each position with a pair can change or stay, so ten such positions already give at least 1,024 versions. Building them all and searching `s` for each is hopeless when `sub` has thousands of characters.

We don't need the versions. Fix the place in `s` where `sub` would start. Now each position of `sub` sits under one character of `s`, and that is the only character it may end up as.

So a position fits in two cases:

- the two characters are already the same, or
- the pair (character of `sub`, character of `s`) is in `mappings`.

The positions don't affect each other. One start works when every position fits on its own. The picture below checks one start of the first example. Watch position 2, where `a` has to become `4`.

<figure data-figure="one-start"></figure>

Searching the whole list for a pair would take up to 1,000 comparisons. Put the pairs in a hash set first, and each check takes one lookup.

Then do this for every start in `s`. A single bad position ruins a start, so stop there and move to the next one. If every position fits, return `true`. If no start works, return `false`.

The picture below runs this on the fourth example, `s = "h4hh4t5"` and `sub = "hats"`. Watch why each of the first three starts ends.

<figure data-figure="every-start"></figure>

### Why it's correct

If a version of `sub` is in `s`, it begins at one of the starts we try. There, every position either stayed the same or used one pair, so every check passes. The other way round, when every check passes, the changes we found build a version that sits in `s`.

The last start is `len(s) - len(sub)`, and it counts. In the fourth example it is the only one that works.

### Two ways to misread a pair

**Backwards.** The pair `[o, 0]` changes an `o` in `sub` into a `0`. It says nothing about changing a `0` into an `o`. The picture below adds each pair in both directions, on `s = "pool"` and `sub = "p0ol"`.

<figure data-figure="both-ways"></figure>

**Chained.** With the pairs `[a, b]` and `[b, c]`, an `a` can't reach `c`, because its position would change twice. So use the set exactly as given, and never join two pairs together. The third example, `sub = "ab"` in `s = "cc"`, is `false` for this reason.

### Cost

Let `n` be the length of `s`, `m` the length of `sub` and `p` the number of pairs. There are `n - m + 1` starts, and each checks at most `m` positions with one lookup each. Building the set takes `O(p)`, so the time is `O(n × m + p)`. With both limits at 5,000, that is about 6 million checks at worst. The set takes `O(p)` space.
