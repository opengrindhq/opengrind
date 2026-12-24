## Try every cut, kept in order or swapped, remembering each piece

A long string can be cut and swapped in a huge number of ways. We see only the result, not the cuts that made it.

The brute force builds every scramble of `s1` and looks for `s2` among them. Four different letters have 22 scrambles. Twenty-six different letters have about 8.5 × 10¹⁶, far too many to build.

So work backwards from `s2`. Suppose the first cut of `s1` leaves two pieces. Whatever happens inside a piece later, its letters stay together. So each piece fills one unbroken stretch of `s2`, and there are only two ways to place them:

- **Kept in order:** the first piece fills the front of `s2`, and the second fills the rest.
- **Swapped:** the first piece fills the end of `s2`, and the second fills the front.

The picture below tries both ways for every cut of `abcd`, against `bdac`. Watch the blue piece and the place it must fill.

<figure data-figure="every-way"></figure>

All six ways fail, so the answer is false, although both strings hold the same letters. Sorting the two strings and comparing them would wrongly say true.

### Each piece is the same question again

In that run, the letters settled every pair of pieces at once. In general, there are three cases for a pair:

- The pieces are equal. They match, because we can keep the order at every cut.
- They hold different letters. They can't match, because cuts and swaps only move letters.
- They hold the same letters in another order. This is the question we started with, on shorter strings, so try its cuts too.

One cut works when both of its pieces match their partners. One working cut is enough.

The same pair can come up again through a different cut. Its answer depends only on where it starts in `s1`, where it starts in `s2`, and its length. So store the answer under those three numbers, and read it the next time. This is recursion with memoization.

The picture below runs this on `abcd` and `cabd`. Four ways to cut the whole strings fail, and each fills a cell. Then the pair `abc` and `cab` needs cuts of its own, and two of its checks read cells that are already filled.

<figure data-figure="walk"></figure>

### Why it is correct

Every scramble starts with some first cut, kept or swapped, and we try them all. So a match is never missed. We say yes only when both pieces match, which gives us real cuts and swaps to follow.

Two slips are common. When the pieces swap, the first one starts at `b + rest`, not at `b + cut`. The two are equal only when the cut is in the middle. And the stored answer needs the length: `a` and `c` start at the same places as `abc` and `cab`, but only the longer pair matches.

### Cost

Let `n` be the length of the strings. A pair has up to `n` starts in `s1`, `n` starts in `s2` and `n` lengths, so there are O(n³) pairs. For 30 letters that is at most 9,455.

Each pair is worked out once. It sorts its letters in O(n log n) and tries fewer than `n` cuts, two ways each. That gives O(n⁴ log n) time. The stored answers take O(n³) space.
