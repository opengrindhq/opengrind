## Try every cut

One removal is easy to choose. The hard part is that each removal blocks its two neighbours, so choosing characters one at a time gets tangled.

Think about the finished string instead. It is some 1s, then some 0s, and either part may be empty. So somewhere in the original string there is a place where the 1s end and the 0s begin. We call that place the cut.

Once the cut is fixed, there is nothing left to choose. Every 0 on its left must go, and every 1 on its right must go. The cut works when no two of those characters are neighbours.

A string of length `n` has `n + 1` cuts, counting both ends. The picture below tries them in order on `01100`, one row for each cut.

<figure data-figure="every-cut"></figure>

This is correct because every allowed result has a cut. For that cut, the forced characters were all removed, so no two of them are neighbours. If every cut fails, no result exists.

But each row reads all `n` characters again. That is O(n²) time, and O(n) space for the list of removed characters. For 10,000 characters it is about 100 million reads.

## Check every cut with two passes

The next cut has just one more character on its left, so most of that reading is repeated. We can read each side once and write down what we learn.

A cut is clean on the left when no two 0s on its left are neighbours. One pass from the left writes that as a true or false flag for every cut. Watch the last step below: a pair of 0s turns the flag false.

<figure data-figure="from-left"></figure>

A cut is clean on the right when no two 1s on its right are neighbours. The second pass comes from the right. Here the flag stays false after the pair of 1s, because every earlier cut still has that pair on its right.

<figure data-figure="from-right"></figure>

Now a scan over the cuts reads two flags for each one, and stops at the first cut that works.

<figure data-figure="find-cut"></figure>

When no cut works, the answer is false. That is the last example, `0011`.

<figure data-figure="no-cut"></figure>

### Why nothing is missed

Two neighbours that must both go can sit in three ways. Both are left of the cut, both are right of it, or the cut runs between them. The flags cover the first two. In the third, the cut has a 0 just before it and a 1 just after it, and the code skips it.

That skip never changes the answer. If both flags are true at such a cut, the cut one place earlier works. The 0 is then on the right, where it may stay.

### Where near misses break

- Saying false whenever a 0 comes before a 1 fails on `010`. Removing the first 0 leaves `10`.
- Removing only all the 1s or only all the 0s fails on `01100`. Its first working cut is in the middle.
- Checking only the right side fails on `000111`. It accepts cut 5, where three neighbouring 0s would have to go.

### Cost

Two passes and one scan do constant work for each cut, so this is O(n) time. The two rows of flags hold `n + 1` values each, so it is O(n) space.
