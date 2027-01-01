## Compare with every letter

You can see at a glance that `k` is a small letter. Code can't: it only compares one character with another. So which comparisons settle the question?

The simplest way is to try every letter. Go through the alphabet, and compare `ch` with the capital and the small form of each letter. Return 1 when a capital matches, and 0 when a small letter does. If nothing matches, `ch` is not a letter, so return -1.

The picture below runs this on the second example, `k`. Each step crosses out the two letters that were just tried.

<figure data-figure="letter-by-letter"></figure>

It is correct, because every letter gets its turn. But `k` took 22 comparisons, and a character that is not a letter takes all 52. The alphabet never grows, so this is still O(1) time and O(1) space. It is just more work than the question needs.

## Check the letter ranges

A computer stores each character as a number, its code. ASCII is the standard list of codes from 0 to 127. In that list, `A` to `Z` are the codes 65 to 90 in order, and `a` to `z` are 97 to 122.

So each group of letters is one unbroken run. To know whether `ch` is inside a run, compare it with the two ends. Nothing in the middle has to be tried. This is called a range check.

In code, comparing two characters compares their codes. A small helper, `is_between`, asks whether `ch` is at or after the first letter and at or before the last. Call it once for each run, then return the answer of the run that holds `ch`. You never have to remember the numbers.

The picture below runs both checks on `k`. Watch how much each step settles: one check crosses out every capital together.

<figure data-figure="two-runs"></figure>

### Between the two runs

The two runs don't touch. Six characters sit between `Z` and `a`: `[`, `\`, `]`, `^`, `_` and the backtick. The next picture runs the same code on `[`, the first of them.

<figure data-figure="between-the-runs"></figure>

This is why one wide check from `A` to `z` goes wrong. It would call `[` a lowercase letter and return 0, but the answer is -1.

### Why it's correct

Every uppercase letter is between `A` and `Z`, and nothing else is. The same holds for the lowercase run. The runs share no character, so at most one check can pass. When both fail, `ch` is not a letter, and -1 is the only answer left.

Both ends belong to their run, so every comparison needs "or equal". Writing `ch < 'z'` loses the last letter: `z` would return -1 instead of 0.

### Cost

The two checks make at most four comparisons, whatever the character is. That is O(1) time. Only a few yes-or-no values are stored, so it is O(1) space.
