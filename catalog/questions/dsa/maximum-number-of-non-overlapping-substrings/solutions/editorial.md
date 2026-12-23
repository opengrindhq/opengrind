## Widen each letter's span, then pick the best set

A string has a huge number of substrings, and taking one good substring can block another. We don't know which ones are worth looking at.

The brute force looks at all of them. A string of 100,000 letters has about 5 billion substrings, and each needs a check. Then we still have to choose among the good ones. We need far fewer candidates.

### Few substrings matter

Take one letter, say `x`. A good substring with an `x` in it holds every `x`. So it covers everything from the first `x` to the last.

That stretch may hold other letters, and they need all their copies inside too. If one has a copy further right, the span must stretch to reach it. Keep reading and stretching until every letter in the span has been checked. Nothing was added that wasn't needed, so this is the smallest good substring that starts at the first `x`.

A letter inside may instead have a copy before the span. Then no good substring starts here, and we drop this span. We lose nothing. The smallest good substring with `x` in it starts at another letter's first copy, and that letter finds it.

The picture below does this for every letter of the second example. Watch the brace: `y` stretches the span of `x`, but the span of `y` itself is dropped.

<figure data-figure="widen"></figure>

That leaves at most one candidate for each letter, so at most 26. They are enough. Any good substring contains the candidate that starts at its first letter. Swapping it for that candidate creates no overlap and never adds length.

### Choose among them

Sort the candidates by where they end. Then take them one at a time and ask: is the best set better with this one or without it?

- **Without it,** the best set is the one we had a step earlier.
- **With it,** we add 1 to the best set of candidates that end before it starts. A table already holds that answer.

The larger count wins. On a tie, the smaller total length wins. Building each answer from smaller ones kept in a table is called dynamic programming.

In the picture below, watch the second span. It gives the same count as the first but costs more length, so it is left out.

<figure data-figure="pick"></figure>

### Two near misses

**Using the first-to-last stretch as it stands.** On `efebf`, the letter `e` gives `efe`. But another `f` sits outside it, so `efe` is not good. The answer is `b` alone.

**Stretching right without looking left.** On `abab`, the letter `b` would give `bab`, which is shorter than the whole string. But there is an `a` before it. The only good substring is `abab`.

### Cost

Finding the first and last copies takes one pass. Each of the 26 letters then reads its span at most once, which is O(26 n) time. Choosing among 26 candidates is tiny beside that. The returned substrings take up to O(n) space, and everything else we store has at most 26 entries.
