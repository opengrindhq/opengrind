## Shortest run with a gcd of 1

Each move changes one value, and there are many orders to try. Trying them all is hopeless: 50 values give 98 choices for every single move. So we ask what a 1 costs.

### When there is already a 1

The gcd of 1 and any number is 1. So a 1 turns its neighbour into a 1 in one move, and that neighbour can do the same.

The picture below spreads the 1 in the first example. Watch the box: each value that is not 1 gets one move.

<figure data-figure="spread-a-one"></figure>

One move writes one place, so no plan can do better. With `ones` values already 1, the answer is `n - ones`.

### When there is no 1

Now we have to make the first 1. Take a run, which is a group of neighbours with no gaps. Joining its values pair by pair leaves the gcd of the whole run in one place.

In the fourth example, every pair of neighbours shares a factor. The three values 6, 10 and 15 share none.

<figure data-figure="make-a-one"></figure>

A run of `L` values has `L - 1` gaps between neighbours. Each move crosses one gap, so making the 1 takes `L - 1` moves. After that, the other `n - 1` values need one move each.

The second part is always `n - 1`. Only the first part depends on our choice, so we want the shortest run with a gcd of 1.

### Find that run

Start a run at each position and take in one value at a time. The gcd of the longer run is the gcd of the old result and the new value, so earlier values are never read again.

Stop as soon as the gcd is 1. Longer runs from that start also have a gcd of 1, but they cost more. The picture below does this on the fourth example. Watch for the green cells, and for what gets crossed out after them.

<figure data-figure="grow-runs"></figure>

The first green run has four values. The next start finds one with three, so stopping at the first run found would be wrong.

If no run has a gcd of 1, some factor divides every value. No move can remove it, so the answer is -1.

### Why it's correct

A value made by moves is always the gcd of some run of the original array. If it is 1, that run has a gcd of 1, and each of its gaps was crossed by a move. So the first 1 costs at least the shortest run's length minus 1.

At that moment only one place holds a 1. Every other place still needs a move of its own. Our plan uses exactly that many moves.

### The trap: checking pairs only

It is tempting to look for two neighbours with a gcd of 1 and give up when there are none. The picture below shows what that misses.

<figure data-figure="pairs-only"></figure>

The same mistake returns -1 on `nums = [6, 10, 15]`, where the answer is 4.

### Cost

There are about `n²/2` runs, at most 1,275 for 50 values. Each needs one gcd, which takes about `log(max value)` steps. That is O(n² log(max value)) time. We keep only a few numbers, so the space is O(1).
