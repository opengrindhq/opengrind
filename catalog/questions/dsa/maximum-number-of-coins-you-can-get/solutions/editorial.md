## Deal out one round at a time

You never get the largest pile of a round. So every pile you take costs you one at least as large, and the hard part is choosing which piles to give up.

Look at the largest pile on the table. It can never be yours, because no other pile beats it. The best you can hope for this round is the second-largest, and the largest is what wins it for you. If two piles tie for largest, one of them counts as the second.

The third participant takes a pile too. Whatever they get is lost, so let it be the smallest.

That settles the round. Scan for these three piles, remove them, and do the same with what is left. The picture below runs this on example 4. Watch the three rows fill: the third participant's row holds only small piles.

<figure data-figure="rounds"></figure>

It is correct, for a reason the next approach makes plain. But it is slow. Each of the `n` rounds scans all the piles left, several times over. With 100,000 piles that is billions of looks. That is O(n²) time, and O(n) space for the copy of the list.

## Sort, then take every other pile

The three rows above have a pattern. Over all the rounds, the third participant got the `n` smallest piles. You and the first participant shared the other `2n`.

So put the piles in order once, and no scan is needed. Skip the `n` smallest. In the rest, neighbours pair up: the smaller one is yours, and the larger one goes to the first participant. Your piles sit at positions `n`, `n + 2`, `n + 4` and so on.

The picture below runs it on the same example. You get the same three piles, this time from the smallest up. Watch the brace: it shrinks by one pair at each step.

<figure data-figure="every-other"></figure>

Making the best choice at each step, and never undoing it, is called a **greedy** algorithm.

### Why it's correct

Each pile of yours was in a round with a pile at least as large, and no two of your piles share that round. So take the 2 largest piles: at most 1 can be yours. Of the 4 largest, at most 2 can be yours, and so on.

That means your best pile is at most the 2nd largest of all. Your second best is at most the 4th largest, and your third best at most the 6th. Taking every other pile gives you exactly those. No way of dealing the rounds can do better.

### The traps

**Making each round from three neighbours.** It feels natural to cut the sorted piles into threes and take each middle one. But then the third participant gets some large piles, when small ones would do. The picture below shows it on the same piles.

<figure data-figure="near-miss"></figure>

It ends with 26, while 32 is possible.

**Starting one place too far.** From position `n + 1`, you add up the first participant's piles. On `piles = [1, 3, 5]` that gives 5, but the answer is 3.

### Cost

Sorting takes O(n log n) time, and the pass after it takes O(n). So the total is O(n log n) time. The pass itself stores only a few numbers. The sort may use up to O(n) extra space, depending on the language.
