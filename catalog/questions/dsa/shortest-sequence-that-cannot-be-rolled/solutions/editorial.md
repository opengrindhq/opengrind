## Try every sequence of each length

The answer is about a sequence that isn't there. We can't look for it in the rolls, and there are many sequences to rule out first.

The simplest way is to try them all, shortest first. To test one sequence, walk the rolls and take each of its faces at the first chance. Taking a face early leaves the most rolls for the faces after it. If the rolls run out before the sequence does, it can't be taken.

The picture below does this for the fourth example, a die with two faces. The grid holds every sequence up to length 3.

<figure data-figure="every-sequence"></figure>

This is correct, because no shorter sequence is skipped. But each length has `k` times as many as the one before. With 10 faces, length 6 alone has a million sequences. Up to the answer's length `L`, that is O(k^L × n) time for `n` rolls. It needs O(L) space for the sequence being tried.

We need a way to settle a whole length at once.

## Cut the rolls into pieces that each show every face

Read the rolls from the start, and stop as soon as all `k` faces have shown. Call that stretch a complete piece. Whatever face a sequence starts with, this piece has it.

Now cut there and start again. The next complete piece has every face too, so it can give the second face, whatever it is. Two complete pieces can give any sequence of length 2. Each complete piece settles one more length.

So we only count pieces. Keep a set of the faces the current piece has shown. When it holds all `k`, add one to the count and empty the set.

The picture below walks the same rolls over the same grid. Watch the grid: each cut settles a whole length, with no sequence tried.

<figure data-figure="walk"></figure>

Cutting at the first chance, and never going back, is called a greedy method.

### Why one longer always fails

Complete pieces show what can be taken. We still need a sequence, one face longer, that can't.

Build it from the face each piece shows last. That face appears in its piece only once, at the very end. So the sequence has to wait through the whole piece to get it. After the last complete piece, ask for a face that the leftover rolls don't show. There always is one, or the leftover would be a complete piece too.

In this example that gives 1, 2, 2, the sequence the brute force stopped at. The picture below looks for it.

<figure data-figure="one-longer"></figure>

So the answer is the number of complete pieces plus one.

### The set must be emptied

Each piece has to show every face by itself. If the set keeps its old faces, every roll after the first piece looks like a complete piece. The picture below makes that mistake on `rolls = [1, 2, 2, 1, 2, 1, 2]` with `k = 2`.

<figure data-figure="stale-faces"></figure>

### Cost

Each roll goes into the set once. Emptying the set costs at most `k` steps, and a complete piece has at least `k` rolls to pay for it. So the walk is O(n) time. The set holds at most `k` faces, so it takes O(k) space.
