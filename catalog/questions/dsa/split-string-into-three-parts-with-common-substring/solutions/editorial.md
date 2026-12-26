## Try every cut

Any of the three pieces may be the shared one, and it may be long or short. We don't know where to cut, or which piece to look at.

The simplest way is to try everything. For each pair of cuts, ask three things. Is the front inside both others? Is the middle? Is the back?

The picture below walks `banana`. Watch how many cuts fail before one works.

<figure data-figure="every-split"></figure>

It is correct, because no cut is skipped. But 100,000 letters allow about 5 billion pairs of cuts. Each pair also needs substring checks, which can read the whole string. That is O(n³) time, and O(n) space for the pieces.

## One pass over the letters

Look at a cut that works. The shared piece sits in one piece as itself, and inside each of the other two. So every letter of it is in all three pieces. The pieces don't overlap, so that makes three separate copies of the letter.

Two copies are too few. The picture below tries every cut of `abab`, where each letter has two.

<figure data-figure="two-copies"></figure>

### Why three copies are enough

Now suppose some letter has three copies, anywhere in the string. Cut just before the second copy and just after it. The middle piece is that single letter. The first copy is in the front, and the third is in the back. So the middle sits inside both, and the cut works.

That settles the question in both directions. A cut that works always gives three copies of a letter, and three copies always give a cut. So we never have to try a cut at all: we only count copies.

Keep one count for each letter, read `s` once, and return true when a count reaches three. If the string ends first, return false. The picture below reads `banana` again. Each copy fills the next cell in its letter's line.

<figure data-figure="count-copies"></figure>

Trying every cut stopped at `ba`, `nan`, `a`. The third `a` shows that `ban`, `a`, `na` works too. Either will do, since we only return true or false.

A string of one or two letters needs no special case. No count can reach three, so the answer is false.

### The copies need not touch

A tempting idea is to look for three equal letters side by side. The picture below runs it on `abaca`, the test `abaca-spread`.

<figure data-figure="side-by-side"></figure>

Each copy has to be in a different piece. The letters between them go along with the front or the back.

### Cost

Each letter is read once, with one addition and one comparison, so this is O(n) time. There are at most 26 counts, however long the string is, so it is O(1) space.

With only 26 letters, we stop even sooner. Among 53 letters, some letter must have a third copy, since 26 letters with two copies each make only 52. So the pass never reads more than 53 letters.
