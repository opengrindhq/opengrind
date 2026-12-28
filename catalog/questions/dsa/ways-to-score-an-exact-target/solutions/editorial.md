## Try every count for each kind

A target can be made from many mixes of questions. Listing the mixes is hopeless: 50 kinds with 50 questions each have `51^50` of them. The count limits add a second problem, because a mix may only use the questions that exist.

So don't list mixes. Handle the kinds one at a time, and keep one number for each total: how many ways the kinds so far can score it. Before any kind, only total 0 can be scored, in one way, by solving nothing.

Now add a kind. To score `t`, solve none of its questions, or 1, or 2, up to its count. Each choice leaves a smaller total for the kinds before. Their ways to score it are already in the row above, so add those boxes up. Keeping answers to smaller questions and building on them like this is called dynamic programming.

The picture below scores 4 with one question worth 2 points and three worth 1 point. Watch the orange boxes in the last row. Most of them were added for the total just before.

<figure data-figure="every-count"></figure>

It is correct, because every way solves one exact number of questions of the last kind. That puts it in exactly one of the boxes added.

For `n` kinds and a largest count of `c`, this takes O(n · target · c) time. Only two rows are kept, so it takes O(target) space. At the limits here that is up to about 2.4 million additions, which would pass. But every box repeats work, and the repeats grow with the counts.

## Running sum over each kind

Compare a total with the total one question lower. In the last row above, total 3 added the boxes for 3, 2, 1 and 0. Total 4 added the boxes for 4, 3, 2 and 1. Three of the four are the same.

So the finished box one question lower already holds almost everything. Solve one more question on top of each of its ways, and they all score `t`. Two things are left to fix:

- **Add** the box straight above, for the ways that solve none of this kind.
- **Take off** the ways that had already solved all `count` questions. One more would make `count + 1`. Those ways started from total `t - (count + 1) × marks` in the row above.

The picture below fills the same grid this way. Orange now marks one ready box in the row being filled, and the boxes above that it already added up. Watch for the crossed box: it is the one that would go over the limit.

<figure data-figure="one-ready-box"></figure>

Each box is now one addition and one subtraction, whatever the count. A total kept up to date like this is called a running sum, and counting with a limit on each kind is called bounded knapsack counting.

### Why it is correct

The ready box counts the ways that solve 0 to `count` questions of this kind. One more question on each makes that 1 to `count + 1`. Take off the `count + 1` part and add the "solve none" part, and exactly 0 to `count` is left. That is the sum the first approach adds up.

Totals must be filled from low to high, so that the ready box is finished when it is read.

### The step people forget

Leave out the subtraction, and a kind never runs out. The picture below has one question worth 2 points and a target of 4.

<figure data-figure="no-limit"></figure>

Two more slips are common:

- Taking off the box at `t - count × marks` removes ways that are allowed. With one question worth 1 point and target 1, it returns 0, not 1.
- After the modulo, the number taken off can be larger than the rest. In C++, Java and JavaScript the remainder is then negative, so add the modulus before taking it.

### Cost

There are `n` kinds and `target + 1` totals, with constant work for each. That is O(n · target) time, about 50,000 boxes at the limits. Only the row before and the row being filled are kept, so the space is O(target).
