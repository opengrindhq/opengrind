## Try every pattern of directions

The length of each move is fixed. Only its direction is ours to choose. The hard part is knowing how many moves we need before we have chosen any directions.

The simplest way is to try everything. With one move there are two patterns, left or right. Each extra move doubles the count. So try every pattern of one move, then of two, then of three, until one lands on the target.

The picture below does this for the target 2. Each row of the grid is a number of moves. Watch the blue cells: they are the places that row has landed.

<figure data-figure="every-pattern"></figure>

It is correct, because no pattern is skipped and shorter ones come first. But 30 moves already have over a billion patterns. For an answer of k moves, the time is O(k × 2^k). The space is O(k), for the pattern being tried.

## Walk up the totals, stop at an even gap

Look at the blue cells of the two-move row again. They sit two apart. The picture below shows why. It takes three moves to the right, then turns the second one around.

<figure data-figure="one-flip"></figure>

**Turning around a move of length L lowers the final position by 2 × L: we lose L, then go back L.** So flips only ever take away an even amount.

Now we don't need the patterns at all. Take the total of the first k moves, all to the right. The gap is how far that total is past the target.

- If the total is short of the target, flips can't help. They only take away.
- If the gap is odd, flips can't close it.
- If the gap is even, they can. Turn around moves whose lengths add up to half the gap.

So add 1, 2, 3 and so on, and stop at the first total whose gap is zero or more and even. The picture below runs this for the target 2, with the same grid as before. Watch the row for two moves: its landings step over the green column. We know that from the gap alone, without trying a pattern.

<figure data-figure="walk-up"></figure>

A route to -2 is the mirror image of a route to 2. So we work with the target's absolute value, its distance from 0.

### Why an even gap always works

Half the gap is never more than the total. And moves of length 1 to k can make any amount up to their total: take the longest move that still fits, then the next. So there is always a set of moves to turn around. Every smaller count was ruled out on the way up, so the first one that works is the fewest.

The trap is stopping at the first total that reaches the target. For 12, that total is 15, after five moves. The gap is 3, which is odd. The answer is 7 moves, not 5.

### Cost

The total of k moves is about k² / 2, so it reaches the target after about √(2 × target) moves. An odd gap adds two more at most. So the time is O(√target): 44,723 moves for a target of a billion. Only a few numbers are stored, so the space is O(1).
