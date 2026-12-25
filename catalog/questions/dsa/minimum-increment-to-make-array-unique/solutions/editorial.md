## Climb until a spot is free

Two equal values clash, so one of them must go up. But it can land on a third value, and then those two clash. How do we choose who moves, and how far?

Picture the numbers 0, 1, 2 and so on as spots in a line. Each value stands on the spot with its own number, and a move takes it one spot up. We want every value on a spot of its own.

Suppose two values meet on the same spot. They can't both stay, so one of them must move. From here on the two are alike, so it doesn't matter which one goes. That move is forced.

This gives a simple method. Take the values in the order given, and keep a set of taken spots. If a value's spot is taken, move it up one and check again. The picture below runs this on `nums = [2, 1, 3, 1, 7, 2]`. Each orange square is a taken spot, and leaving it costs one move.

<figure data-figure="one-spot-up"></figure>

Every move was forced, so no other plan uses fewer.

The waste is in the climbing. When many values are equal, each one climbs past all those before it, checking every spot again. With `n` equal values that is about n²/2 checks, so the time is O(n²). The set holds `n` spots, which is O(n) space.

## Sort, then take the next free spot

The order of the values doesn't change the total, because either of two clashing values may move. So we can choose the order that makes the free spot easy to find.

Go from smallest to largest. Each value then has only two cases:

- **It is above the last spot taken.** Nothing has reached that high, so it stays where it is.
- **It is not above it.** Every spot from the value up to the last one taken is full. So the value goes to the last spot plus one.

Both cases fit in one line: `slot = max(x, last + 1)`. The set is gone, and so is the climb. The picture below uses the same list. Watch the bottom row, which marks `last` as each step begins: the new spot comes from it and the value alone.

<figure data-figure="next-spot"></figure>

Compare the two pictures. Different values did the moving, but both runs filled the same spots and made 6 moves.

### Why every spot in between is full

Take a value that is not above `last`. The value before it was no larger, and it ended at `last`. It either stayed there or was pushed up past spots that were all full. So there is no gap between the new value and `last`.

A spot stays empty only when a value starts above it, as the 7 does with spot 6. Later values are no smaller and can't go down, so none can use it. Taking the nearest free spot and never going back makes this a greedy method.

### Two traps

It isn't enough to check whether a value equals the one before it. After a move, the earlier value may stand higher than the next one. The picture below shows this mistake on `nums = [1, 1, 2, 2]`.

<figure data-figure="only-equal"></figure>

The second trap is the starting value of `last`. Spot 0 is a real spot, so `last` starts at -1. If it starts at 0, a first value of 0 is pushed up for nothing. On `nums = [0]` that returns 1, but the answer is 0.

### Cost

Sorting takes O(n log n) time. The walk after it does constant work for each value, which is O(n). So the total is O(n log n) time. The sorted copy takes O(n) space.
