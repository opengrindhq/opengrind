## Try every ordered pair

For every ordered pair of different ideas, build the two swapped words and check that neither is already in the list. Count the pairs that pass.

This is correct, because it applies the rule exactly. But with fifty thousand ideas there are about two and a half billion ordered pairs, so this is O(n^2 * L) time at the limits, where `L` is the longest word. Space is O(n * L) for the list and its set.

## Group by first letter, then count the free tails

A swap only changes first letters. Put every idea into a group for its first letter, keyed by the rest of the word (its tail). Take two different first letters, `a` and `b`. An idea `a + x` pairs with an idea `b + y`, and the swap gives `b + x` and `a + y`. The swap fails exactly when `b + x` is already in the list, which means `x` is a tail in group `b`, or when `a + y` is, which means `y` is a tail in group `a`.

So the valid choices are the tails of group `a` that are not in group `b`, paired with the tails of group `b` that are not in group `a`. Let `shared` be the number of tails the two groups have in common. The count for the ordered pair is (size of group a minus shared) times (size of group b minus shared). Add that over all ordered pairs of letters. There are 26 by 26 pairs, and building the groups costs O(n * L), so the total is about O(n * L + 26^2 * n) time.

On the first example, `red`, `blue`, `green`, every letter has a single tail and no tail is shared. Each of the six ordered pairs of letters contributes 1 * 1, so the answer is 6.

The total can pass 2^31 at the limits, so use a 64-bit integer for it.
