## Interval DP over removable stretches

Deleting three values closes a gap, and that can bring together values that stood far apart. So the order of the moves matters, and we don't know which three should go first.

We could try every first move, then every second move, and so on. That is correct, but a list of 100 values allows far too many orders.

The tempting shortcut is one scan from the left, deleting each progression it meets. The picture below runs it on `[10, 1, 2, 3, 20, 30]`. Watch the 10.

<figure data-figure="one-scan"></figure>

Scanning again until nothing changes doesn't save it. In `[1, 4, 7, 5, 3, 5, 6]`, deleting 1, 4, 7 first leaves four values stuck. Deleting 7, 5, 3 first lets 4, 5, 6 go too, and leaves only one.

### Ask which stretches can clear

So we don't choose an order. We ask a yes-or-no question about every stretch, meaning a run of neighbouring places: can it be deleted completely?

Take the first value of the stretch. It must leave in some move, with two later values. The picture below shows what has to happen for that move.

<figure data-figure="what-goes-first"></figure>

The gaps and the rest are shorter stretches, with the same question. So we answer short stretches first and write the answers down. That is called interval dynamic programming. The code keeps two tables:

- `triple[l][r]` says the stretch clears with its first and last value in the same move. Some middle value is halfway between them, and both gaps clear.
- `clears[l][r]` says the stretch clears in any way. The first value's triple ends somewhere, and the rest after it clears.

In the code, `r` is one past the last place, so an empty stretch has `l == r`. It always clears.

The picture below runs the fourth example, `[1, 4, 7, 5, 3, 5, 6]`. It stops at each progression the code finds, whether or not its values are neighbours. Watch the last two steps: the same three numbers, with a different 5 in the middle.

<figure data-figure="stretches"></figure>

The first middle value that fits may fail, so the code tries each one until a triple works. The cells it never fills have no triple that works, so those stretches can't clear.

### Keep the fewest values

The whole list may not clear. So walk along it and work out `kept[i]`, the fewest values left from the first `i`. There are two choices:

- The last of them stays. That is one more than `kept[i - 1]`.
- A stretch that ends there clears. Then the count is `kept[j]`, where `j` is the place the stretch starts.

The picture below walks the same list. Watch the last box drop once the long stretch clears.

<figure data-figure="fewest-left"></figure>

### Why it is correct

While the first value's triple waits, its three values stand still. No move can use values from both sides of one that still stands, so each gap clears on its own. The rest is cut off in the same way until the triple goes. After that nothing is left in front of it. We try every middle and every end, so no way to clear a stretch is missed.

In the final list, the values that stay never move. Everything between two of them was cleared on its own, and the walk tries every such stretch.

The usual slip is to forget the gaps. On `[2, 2, 5, 2, 2]`, the values 2, 2, 2 at places 0, 1 and 4 form a progression. But the 5 and the 2 between them can never go, so all five values stay.

### Cost

There are about `n²/2` stretches. Each tries up to `n` middles, then up to `n` ends for the first triple. So the time is O(n³). For 100 values that is a few hundred thousand small steps. The two tables take O(n²) space.
