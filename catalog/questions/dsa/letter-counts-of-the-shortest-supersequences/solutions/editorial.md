## Double as few letters as possible

The answer is about strings, but there are far too many strings to try. With 16 letters, even the shortest ones can be 32 long. We need something smaller to search.

So ask what one letter is ever used for. The word `ab` needs some `a` before some `b`. The first `a` and the last `b` are the best ones to use. Copies in between are never needed, so no letter needs more than two.

Two copies are also as good as it gets. Put one at the front and one at the back. Then the letter can come before or after anything. The picture below builds a string this way for the words `aa`, `ab`, `bc`, `cb` and `db`.

<figure data-figure="two-copies"></figure>

Only the letters used once still need an order. Draw each word as an arrow from its first letter to its second. The letters used once can stand in order when no arrows between them form a loop.

A loop means some letter must be doubled. It doesn't mean they all must. The picture below follows that wrong rule on the first example, beside one letter that is enough.

<figure data-figure="double-them-all"></figure>

So choose which letters appear once, and make that set as big as possible. A letter with a word like `aa` can't be in it. Try the sets from biggest to smallest.

To test a set, take a letter that no remaining letter has an arrow into. It can safely go first. Repeat on the rest. If no such letter exists, the rest holds a loop and the set fails. This way of ordering is called a topological sort.

The picture below runs this on the same five words. Watch the sets of two letters: one fails and two work, so there are two answers.

<figure data-figure="fewest-first"></figure>

The first size that works gives the shortest strings, because each letter outside the set adds one to the length. Finish the whole size before stopping, since every set that works there is a different answer.

With `m` letters there are up to `2^m` sets. Placing one set's letters takes up to `m` rounds, each looking at up to `m` letters. That is O(2^m · m²) time. Beyond the answer, it stores only a few numbers for each letter, so O(m) space.

## Look up the rest of the set

Testing each set from scratch repeats work. Testing `b, c, d` takes out `d`, and then asks about `b, c`. But `b, c` is a set of its own, with its own test.

Taking out one letter always leaves a smaller set. So judge a set only after the sets inside it, and remember each verdict. Then a set needs one step: find a letter that can go first, and look up the rest.

Store a set as a number, with one bit for each letter. This is called a bitmask. Taking out a letter makes the number smaller. So counting up from 0 always reaches the rest before the set that needs it.

The picture below judges every set for the same five words. Watch the "rest" pointer: it always lands on a set that already has its colour.

<figure data-figure="reuse-the-rest"></figure>

At the end, keep the sets that work and have the most letters. In each array, letters in the set get 1 and the other letters in the words get 2.

### Why it is right

Suppose no arrow goes into `d` from the rest of the set. Then `d` can't be part of a loop. So the set has a loop exactly when the rest has one, and any such `d` gives the same verdict.

If every letter has an arrow into it, walk the arrows backwards. You never run out, and there are finitely many letters, so you come back to one you have seen. That is a loop.

Letters with a word like `aa` are the easy thing to miss, because that word draws no arrow to another letter. On `forced-and-loop`, the words are `ee`, `ef` and `fe`. Without the rule for `ee`, `e` and `f` look equally good, and a wrong second array comes out.

### Cost

There are `2^m` sets, at most 65,536. Each looks at up to `m` letters, with one bit operation for each. That is O(2^m · m) time. One verdict for each set takes O(2^m) space, beyond the answer.
