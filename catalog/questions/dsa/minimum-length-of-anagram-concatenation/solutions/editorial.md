## Try every piece length

We don't know `t`, and we don't know where the cuts go. But rearranging a string never changes its length. So all the pieces are equally long, and one number fixes every cut.

The simplest way is to try each length, shortest first. Skip a length that doesn't divide the length of `s`, because its last piece would be short. For the others, sort the first piece, then sort each later piece and compare. Two pieces are rearrangements of each other exactly when they sort to the same letters.

The picture below runs this on the last example. Every row is the same string, cut in a different way. Watch for a row with no red.

<figure data-figure="every-length"></figure>

It is correct, because every possible length is tried in order. Sorting all the pieces costs O(n log n) at most, and that is repeated for each length that divides `n`. The sorted pieces take O(n) space.

Four lengths failed before we reached the answer. Three of them could never have worked, however the letters were ordered. We can find those before reading a single piece.

## Split the letter counts into equal shares

Every piece holds the same letters. So 8 a's in 4 pieces means exactly 2 in each. If the total can't be shared equally, that number of pieces is impossible, and we know it without looking at a single cut.

The picture below does this for both letters. Watch the columns disappear.

<figure data-figure="fair-shares"></figure>

The number of pieces must divide every letter's total. So it must divide their greatest common divisor, `g`. Here `g` is 4, which leaves 4, 2 or 1 pieces.

The totals say how many of each letter there are, but not where they sit. So each number of pieces left still has to be checked on the string. Count the letters of the first piece, then compare every later piece with those counts. Start with the most pieces, because they are the shortest.

The picture below goes back to the rows. The rows crossed out with no colour are never read.

<figure data-figure="fewer-cuts"></figure>

### Why it is correct

A number of pieces that doesn't divide `g` leaves some letter without an equal share, so skipping it loses nothing. Every other number is checked piece by piece. We go from the most pieces to the fewest, so the first cut that passes has the shortest pieces.

It is tempting to stop at `g` and return `n / g`. On `aabbba` both letters appear 3 times, so that returns 2. But the pieces are `aa`, `bb` and `ba`. No shorter cut works there, and the answer is 6.

### Cost

Checking one number of pieces reads the string once, which is O(n). We do it for each divisor of `g`, so the time is O(n × d(g)), where d(g) is how many divisors `g` has. That is at most 128 when `n` is up to 100,000. Counting replaces sorting, so the log factor goes too.

The counts hold at most 26 letters each, so they take O(1) space. The Python code also copies one piece at a time to count it.
