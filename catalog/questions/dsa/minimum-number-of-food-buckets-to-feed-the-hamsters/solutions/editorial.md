## Walk left to right, feeding each hungry hamster on its right when possible

A hamster can often be fed from two sides, and one bucket can feed two hamsters. So the side we pick for one hamster changes what the next one needs.

The slow way is to try every set of empty spots and keep the smallest set that feeds everyone. A row with `k` empty spots has `2^k` sets. That is hopeless for a row of 100,000 spots.

Go from the left instead, and stop at the first hungry hamster. Everyone behind it is already fed. It needs a bucket right before it or right after it, so compare the two.

<figure data-figure="which-side"></figure>

The bucket before it can only reach back, to a hamster that already has food. The bucket after it can also reach the next hamster. So the spot after is never worse.

### Why this gives the fewest

Take any plan that feeds everyone and agrees with our buckets so far. Suppose it feeds this hamster from the spot before. Move that bucket to the spot after, if that spot is empty.

The hamster is still fed, and so is everyone behind it. The plan has no more buckets than it had. The same argument then holds at the next hungry hamster. Taking the best choice at each step, and never undoing it, is called a greedy algorithm.

The picture below runs this on the first example. Watch hamster 2: the bucket placed for hamster 0 already feeds it, so it costs nothing.

<figure data-figure="feed-row"></figure>

### When the spot after is taken

If a hamster sits there, or the row ends, the bucket has to go before. If that isn't possible either, this hamster can never be fed, and the answer is `-1`.

Our earlier choices can't cause that. It happens only when neither neighbour is an empty spot in the row we were given. The next picture has a bucket that must go before its hamster, then a hamster nothing can feed.

<figure data-figure="no-room"></figure>

### Prefer the spot after, not before

Taking the spot before a hamster also feeds everyone, so it looks just as good. It isn't. The picture below runs that mistake on `hamsters = "...H.H"`.

<figure data-figure="before-first"></figure>

The ends of the row are the other trap. On `"HH.."`, hamster 0 has no spot before it. In Python, `hamsters[-1]` quietly reads the last spot, which is empty. Code that skips the check puts a bucket there and returns `2` instead of `-1`.

### Cost

Each spot is visited once with constant work, so this is O(n) time, where n is the length of the row. The list `food` remembers where the buckets are, so it is O(n) space.
