## Try every substring

A 1 lowers a substring's score, but it can also join two good stretches of zeros. So we can't tell at a glance where the best substring starts or ends.

First, make the score easy to add up. Count each 0 as worth 1 and each 1 as worth -1. Zeros minus ones is then just the sum of what the characters are worth.

The simplest way is to try every substring. Fix a start, then stretch to the right. Each new character adds its worth to the score so far. Keep the largest score seen.

The picture below does this on the second example, `1101`. Each step adds one character and writes one score.

<figure data-figure="every-substring"></figure>

It is correct, because no substring is skipped. But 10,000 characters have about 50 million substrings. That is O(n²) time and O(1) space, which is too slow. We need a way to rule out many substrings without scoring them.

## Keep the best substring ending here

The grid was filled by rows, one start at a time. Look at one column instead: all the substrings that end at the same place. Only the best of them can be the answer. Can we find it without scoring the whole column?

The picture below compares two substrings that end at the same 0. Watch what the later characters do to each.

<figure data-figure="same-end"></figure>

Both gain the same characters from here on. So the one that is ahead now stays ahead, and the other can be dropped for good. All that separates them is the part in front. If it scores below zero, start fresh. If it scores above zero, carry on. At exactly zero they are level, and either will do.

That leaves one substring to keep as we walk. Call its score `current`. At each character there are only two candidates: `extended = current + worth`, or `worth` alone. The larger becomes the new `current`, and `best` remembers the largest `current` so far.

The picture below walks `100100`, one column at a time. Each step crosses out the losing start in this column and every later one. Watch the 1 at place 3: the two zeros before it make it worth crossing.

<figure data-figure="walk"></figure>

This is Kadane's algorithm, the usual way to find the largest sum of neighbouring numbers. Here the numbers are 1 and -1.

### Why nothing is missed

Every substring ends somewhere, and `current` was the best score ending there. So the largest `current` is the largest score of all. A start is crossed out only when another start is at least as good for every later end.

The picture below walks `0111000`. Its first two characters cancel out, so at place 2 the two open substrings are level. Dropping either one loses nothing.

<figure data-figure="level"></figure>

### When there are no zeros

A tempting version resets the score to 0 whenever it drops below zero. But 0 is the score of no characters at all, and a substring needs at least one. On `111` that version returns 0, but the answer is -1.

The picture below walks that string. Both `current` and `best` begin at the first character's worth, not at 0.

<figure data-figure="only-ones"></figure>

### Cost

Each character takes one addition and two comparisons, so this is O(n) time. Only a few numbers are kept, so it is O(1) space.
