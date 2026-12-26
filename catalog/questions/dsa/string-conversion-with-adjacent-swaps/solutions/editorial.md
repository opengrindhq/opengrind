## Settle the letters from a to z

Every swap and every raise gives a new string to continue from, and nothing says which move is the right one.

The direct way tries them all. From the start, make every possible move, then every move from each result, until the target turns up. That is far too slow. Ten different letters already have more than 3 million orders, before a single raise. Each extra letter multiplies that again.

So ask what a move really changes. The picture below makes one swap and one raise. Watch the copies of each letter under the string.

<figure data-figure="moves"></figure>

Swaps can build any order, so the order of the start never matters. Only the number of copies of each letter does. We compare what we **have** with what the target **needs**, one letter at a time.

Begin at letter `a`, because nothing can rise into it. The picture below counts both strings, then compares. We have too few copies of `a`, and no move can make one.

<figure data-figure="short"></figure>

Now suppose we have too many. The extra copies are the **surplus**. They can't stay and can't go down, so they must rise, in whole bunches of `k`. There they become copies of the next letter. The next picture does this for one letter after another. Watch the orange copies move up.

<figure data-figure="settle"></figure>

### Why it is correct

At letter `a` there is no choice. No copy can arrive, so exactly the surplus has to leave. If it doesn't split into bunches of `k`, the answer is false.

Now we know how many copies `b` receives, so there is no choice there either. The same holds for every letter up to `z`. So a failed check really means false. A method that takes the only safe step each time is called **greedy**.

If every check passes, the moves exist. Go from `a` to `z`, swap the surplus together, and raise it bunch by bunch. Then swap the letters into the target's order.

Nothing can rise past `z`, but no surplus is ever left there. Both strings have the same length. Once the other letters are settled, `z` has exactly what it needs. The code checks it anyway.

### Two slips to avoid

The first slip is to raise any surplus without checking its size. The picture below shows it on `aa` and `ba`, with `k` equal to 2.

<figure data-figure="lone-copy"></figure>

The second slip is to compare each letter with the start's own copies, and forget the ones that rose.

<figure data-figure="no-raise"></figure>

Raised copies can also rise again. In `aaaa` to `bbcc` with `k` equal to 2, all four copies rise to `b`, and two of them go on to `c`.

### Cost

Counting reads each string once, and settling takes 26 steps at most. That is O(n) time. The counts take 26 places for each string, however long it is, so they need O(1) space.
