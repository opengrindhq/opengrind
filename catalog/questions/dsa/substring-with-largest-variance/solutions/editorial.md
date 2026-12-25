## Count every substring

The largest gap can hide in any substring, and we don't know which one.

So look at all of them. Pick a start, then add one letter at a time and keep a count for each letter. After each letter, the variance is the largest count minus the smallest count among the letters present.

The picture below does this for `bbaaa`, one start at a time.

<figure data-figure="every-piece"></figure>

Count only letters that are present. An absent letter has count 0, and using it would give `qqqqq` a variance of 5 instead of 0.

This is correct, but 10,000 letters have about 50 million substrings. Each needs a look at 26 counts. That is O(n² · 26) time and O(26) space, which is too slow.

## Best run for each pair of letters

Every gap is between two letters. So suppose someone told us which two: `a` is the common one and `b` the rare one.

Now score the string. Each `a` counts +1 and each `b` counts -1. The total of a substring is then its `a`s minus its `b`s, which is the gap we want. We need the run of letters with the largest total.

Read the string once and keep the best total of a run ending at the current letter. If the letters in front total below 0, they only pull the run down, so drop them and start again from 0. This is Kadane's algorithm, the one-pass way to find the run with the largest total.

There is one catch. A run of `a`s with no `b` has a high total, but it is a count of one letter and not a gap. So keep a second total: the best run ending here that contains a `b`.

- **At a `b`,** every run ending here contains it. Both totals become the same number.
- **At an `a`,** both totals grow by 1. The second must keep the letters in front, even when they total below 0, because its `b` is there.

The picture below scans `bbaaa` twice, first with `a` counting up, then with `b`. In the first scan, watch the last three letters. The first total reaches 3 with `aaa`, which has no `b`. The second reaches 2 with `baaa`, and 2 is the answer.

<figure data-figure="walk"></figure>

Nobody tells us the two letters, so try every choice. The order matters: `a` over `b` and `b` over `a` are different scans. The picture below shows the scans for `xyxxyz`, which has three letters.

<figure data-figure="pairs"></figure>

### Why nothing is missed

The best substring has a most common letter and a rarest one, and one of the scans uses exactly those two. In that scan its total is its variance, so the scan finds at least that much. It never finds too much either: every total we compare belongs to a real substring that holds both letters, or to one with a total of 0 or less.

### Where it goes wrong

Forgetting the second letter returns 4 on `aaaab`, where the answer is 3. Remembering that a `b` was seen after dropping it returns 1 on `ba`, where the answer is 0. Keeping only one total, and dropping the `b` with it, returns 1 on `bbaaa` instead of 2.

### Cost

There are at most 26 × 25 = 650 choices of two letters, and each scan reads `n` letters. That is O(26² · n) time, about 6.5 million steps for 10,000 letters. A scan keeps two totals and nothing that grows with the string, so the space is O(1).
