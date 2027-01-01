## Check every lowercase copy against every capital

A letter can have many copies in both forms, mixed in with other letters. One copy in the wrong place is enough to rule it out.

The rule is about pairs: one lowercase copy and one capital of the same letter. So check them all. A letter counts when it has at least one pair, and in every pair the lowercase copy comes first.

The picture below runs this on the second example, `MmMnNm`. Each cell of the grid is a lowercase letter with a capital. Blue means the right order, and orange the wrong one. Look at row `m`: the first `m` has one pair of each colour.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But a word of 100,000 lowercase letters and 100,000 capitals has 10 billion cells. That is O(n²) time, and O(n) space for the two lists of positions.

## One pass with the last lowercase and the first capital

Most of those pairs tell us nothing new. Take the lowercase copy furthest right and the capital furthest left. If even those two are in the right order, every other pair of that letter must be too.

So one pair settles each letter: its last lowercase copy and its first capital. We can find both in one pass:

- At a lowercase letter, write its position, replacing any older one. The newest is the last so far.
- At a capital, write its position only if there is none yet. The first one stays.

The picture below reads the same word once. Watch the grid: a second capital crosses out a column, and a newer `m` crosses out a row. One pair per letter is left.

<figure data-figure="one-pass"></figure>

After the pass, go through the 26 letters. Count each one that has both positions, with the lowercase one smaller.

### Why two positions are enough

Say the last lowercase copy is before the first capital. Any other lowercase copy is further left, and any other capital is further right. So every pair is in order, and the letter is special.

If the last lowercase copy is after the first capital, those two are a pair in the wrong order. The letter is not special.

### The traps

Keeping the first lowercase copy looks natural, since we keep the first capital. On `aAa` it compares position 0 with position 1 and returns 1. The second `a`, after the capital, is never looked at. The answer is 0.

The opposite slip is to replace the capital's position each time. On `aAaA` that compares the `a` at 2 with the `A` at 3, and again returns 1 instead of 0.

A letter not seen yet has position -1, which is less than every real position. So a word with only a capital, such as `Q`, looks like it is in order. Check that the lowercase position is not -1 before comparing.

### Cost

The pass does constant work for each character, and the count looks at 26 letters. That is O(n) time. The two lists hold 26 positions each, whatever the length of the word, so the space is O(1).
