## Check each resident against all pairs

The pairs are listed in no useful order. Everything about one resident is scattered through the list.

The simplest way is to take the residents one at a time. Scan the pairs to see if this resident trusts anyone. If they do, they can't be the judge. If they don't, scan again and count the pairs that end at them. A judge needs `n - 1`, one from everybody else.

The picture below does this on the first example. Watch the top row for the resident being tested: one match there rules them out.

<figure data-figure="test-each"></figure>

This is correct, because it tests the two rules exactly as they are written. But every resident means going back over the same pairs. With 1,000 residents and 10,000 pairs, that can be about 20 million pairs read. For `n` residents and `m` pairs it is O(n · m) time and O(1) space.

## Count trusts given and received

Both rules are about how many arrows touch a resident. A judge has no arrow going out and `n - 1` coming in.

One pair is one arrow, so it changes only two counts. The resident it starts at gives one more trust. The resident it ends at receives one more. So one pass over the pairs gives everybody's counts at once.

<figure data-figure="count-pairs"></figure>

Now go through the residents and look for `0` given and `n - 1` received. No pair is read again.

<figure data-figure="find-fit"></figure>

In a graph, these counts have names. The arrows coming into a node are its in-degree, and the arrows going out are its out-degree.

### Why both counts are needed

No pair repeats and nobody trusts themselves. So `n - 1` received means `n - 1` different residents, which is everybody else. With `0` given, both rules hold.

There can't be two judges. Each would have to trust the other, and a judge trusts nobody. So we can stop at the first resident who fits.

Checking only one count goes wrong. In the third example, below, resident 1 trusts nobody but resident 4 doesn't trust them.

<figure data-figure="nobody-fits"></figure>

The other half fails too. In `trap-most-trusted`, everybody else trusts resident 4, but resident 4 trusts resident 2. Looking only at trust received returns 4, and the answer is `-1`.

A town of one needs no special case. That resident has `0` given and `0` received, and `n - 1` is `0`.

### Cost

Each pair is read once, and then each resident is checked once. That is O(n + m) time. The two counts for each resident take O(n) space.
