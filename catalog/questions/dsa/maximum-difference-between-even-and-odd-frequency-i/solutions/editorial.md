## Work out every pair

We need two letters, one with an odd count and one with an even count. The string shows neither count. A count can also change from odd to even as we read on.

So count first. Keep one count for each letter, and read the string once. The picture below does this for the third example, `abcbdabcab`. Watch the colours change: blue is an odd count, orange an even one.

<figure data-figure="count-letters"></figure>

After the last letter the counts are final: `a` has 3, `b` has 4, `c` has 2 and `d` has 1. The letters' order no longer matters.

The simplest way on is to try every pair. Split the counts into odd and even, subtract every even count from every odd count, and keep the largest difference. In the picture below, each cell of the grid is one pair.

<figure data-figure="every-pair"></figure>

The answer is 1, from `a` and `c`. Notice that `b` has the most letters, but its count is even, so it can only be taken away.

No pair is skipped, so this is correct. Counting takes O(n) time for `n` letters. With `k` different letters there are at most k² pairs, so the whole takes O(n + k²) time. We also store the differences, which is O(k²) space. There are only 26 letters, so that is at most 13 × 13 = 169 pairs. It is fast enough, but most of that work isn't needed.

## Largest odd count minus smallest even count

Look along a row of that grid. The odd count stays the same, and the smaller even count always gives the larger difference. Now look down a column. The even count stays the same, and the larger odd count always wins.

So each side can be chosen on its own. Take the largest odd count and the smallest even count. One pass over the counts finds both.

The picture below runs this on the same string. Watch the grid: each count we drop rules out a whole row or column of pairs, and we never subtract any of them.

<figure data-figure="pick-sides"></figure>

The code starts both kept counts at 0, which means "none yet". That is safe, because every letter in the string has a count of at least 1.

### Why it's correct

Take any pair. Swap its odd count for the largest odd count, and the difference can't go down. Swap its even count for the smallest even count, and it can't go down either. So no pair beats the one we return.

### The traps

- **Most common minus least common.** That ignores which count is odd. On `aaabbbbc` it takes 4 minus 1 and returns 3. But 4 is even and 1 is odd, the wrong way round. The answer is 3 − 4 = −1.
- **Letters that aren't there.** With 26 counters, an absent letter has a count of 0, and 0 is even. On `aabbb` that gives 3 − 0 = 3, but the answer is 3 − 2 = 1. Skip counts of 0.

### Cost

Reading the string takes O(n) time. Checking the counts takes at most 26 more steps, so the whole is O(n) time. We store at most 26 counts and the two we keep, which is O(1) space.
