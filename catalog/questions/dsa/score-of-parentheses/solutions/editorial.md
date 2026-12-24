## Split into groups and recurse

One bare pair is easy to score. The hard part is that a wrap doubles everything inside it, however deep that goes.

So follow the rules as they are written. Read from the left and count the pairs still open. Each time the count returns to zero, one top-level group has ended. If the group is `()`, it is worth 1. Otherwise, take off its outer pair, score the inside the same way, and double it. Add up the groups.

Using the same function on a smaller piece like this is called recursion. The picture below runs it on the second example, `(()(()))`. Watch the chain go down to a bare pair, then the scores double on the way back up.

<figure data-figure="inside-out"></figure>

It is correct because each step is one of the three rules. The one thing to handle apart is the bare pair: twice an empty inside would give 0.

Each level copies and reads the inside again. Twenty-five nested pairs mean strings of 50, 48, 46 characters, and so on. For n characters that is O(n²) time. The copies all wait until the innermost one is done, so it is O(n²) space too. At 50 characters this is fine, but we read the same brackets many times.

## Count bare pairs by their depth

Only a bare pair creates points. A wrap only doubles what is already there. And doubling a sum is the same as doubling each part of it.

So a wrap doubles each bare pair inside it separately. The picture below shows this. The first bare pair is inside one wrap, so it is worth 2. The second is inside two, so it is worth 4. Together they make 6.

<figure data-figure="doubled"></figure>

A bare pair with `d` pairs around it is worth 1 doubled `d` times, which is 2 to the power `d`. The number of pairs around it is its depth. We don't need to cut the string at all. We only need the depth at the moment each bare pair closes.

Read once, from left to right. A `(` raises the depth by one, and a `)` lowers it by one. If the character just before that `)` is a `(`, the two form a bare pair. Add 2 to the power of the depth, read after lowering it.

The picture below draws each bracket one row lower for every pair around it. Watch which closing brackets add something.

<figure data-figure="one-read"></figure>

### Why it's correct

Every bare pair is added exactly once, when its `)` is read. At that moment, the open pairs are exactly the ones around it, so each doubling is counted. Nothing else creates points.

A tempting mistake is to add at every `)`. The picture below runs that on `(()())`. The last `)` closes the wrap, whose doubling is already in both bare pairs. It adds 1 more and returns 5 instead of 4.

<figure data-figure="wrap-scores-too"></figure>

The other mistake is to read the depth before lowering it. The bare pair then counts itself as a wrap, and every score comes out doubled. On `(((())))` that gives 16, not 8.

### Cost

Each character is read once, with constant work, so this is O(n) time. It keeps only the depth and the score, so it is O(1) space. The largest score comes from 25 nested pairs: 2 to the power 24, about 16.8 million. That fits in a 32-bit integer.
