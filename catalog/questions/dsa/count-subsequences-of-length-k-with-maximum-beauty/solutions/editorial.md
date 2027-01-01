## Try every set of letters

Many choices share the largest beauty, and a string of 200,000 letters has far too many choices to list. So we need to count them without writing them out.

Two facts help. First, the beauty depends only on **which letters** are picked, not on where they sit. Second, once the letters are fixed, each one can sit at any of its positions. A letter that appears 3 times gives 3 options, and the options of different letters multiply.

So take every set of `k` different letters. Add their counts to get the beauty, and multiply their counts to get the ways. Keep the largest beauty and the total of the ways that reach it.

The picture below does this for `s = "bcbdebcade"` and `k = 3`. Watch the seventh set, where a larger beauty throws away the whole total so far.

<figure data-figure="every-set"></figure>

Every set is tried, so the count is right. But 26 letters have over 10 million sets of 13. The time is O(n + C(26, k) × k), where C(26, k) is the number of sets, and the space is O(k). That is too much work for an answer we can work out directly.

## Pick the best letters and count the tie choices

Look at the sets that won: b c d, b c e and b d e. They all have b, none has a, and they differ only in which of c, d and e they take.

That is no accident. Rank the counts from largest to smallest. The first `k` counts add up to the largest beauty, and the `k`-th one is the **cut-off**. Comparing a letter's count with the cut-off settles its part:

- **Above it:** the letter is in every best choice.
- **Equal to it:** the letter is tied. Some of the tied letters fill the places left.
- **Below it:** the letter is in no best choice.

The picture below settles one letter at a time.

<figure data-figure="cut-off"></figure>

Now one question is left: how many ways are there to take 2 of the 3 tied letters? This number is a **combination**, also called a binomial coefficient.

Build it one letter at a time. The newest letter is either left out or taken. Left out, all the letters come from the ones before it. Taken, one fewer is needed from them. Add the two. This is Pascal's rule, and the picture below fills a grid with it.

<figure data-figure="choose-ties"></figure>

The last step multiplies three parts: the positions of the letters above the cut-off, the sets of tied letters, and the positions inside each set.

### Why nothing is missed

Every best choice has all the letters above the cut-off. If one were missing, it could replace a letter with a smaller count and raise the beauty. The remaining places then need letters at the cut-off, and any of the tied ones will do. So the three parts cover every best choice, each exactly once.

The ties are where wrong answers come from. Taking just the first `k` counts returns 1 on `s = "abc"`, `k = 1`. The answer is 3, because any of the three letters will do.

The cut-off must be multiplied in once for **each** place it fills. On `s = "aabbcc"`, `k = 2`, multiplying it in only once gives 6. The answer is 12.

With fewer than `k` different letters there is no `k`-th count, so return 0 first.

### Cost

Counting the letters takes O(n) time. Everything after that works on at most 26 counts, and the grid has at most 27 rows and 27 columns. So the time is O(n) and the space is O(1). Take the remainder by `10^9 + 7` after each product, so the numbers stay small.
