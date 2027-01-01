## Check every gap

There can be a huge number of ways to cut an array. Listing them is hopeless for more than a few dozen values. We have to count them without making them.

Look at one gap between two neighbours. A cut there is bad only when some value is on both sides of it. That depends on the array alone, not on where the other cuts go. So every gap is either forbidden in all good ways, or free in all of them.

A free gap is one choice: cut or join. The picture below makes that choice for `[7, 9, 7, 9, 6, 8]`, which has two free gaps.

<figure data-figure="choices"></figure>

Each free gap doubles the count. So start at 1 and double it for every free gap.

To test a gap, keep the values on its left in a set. Then read the right side until one of them turns up again. The picture below does this for each gap. The grid at the bottom tints every position read.

<figure data-figure="every-gap"></figure>

This is correct, but it reads the right side again for each gap. When no value comes back, every read runs to the end. That is O(n²) time: about 5 billion reads for 100,000 different values. The set holds up to `n` values, so the space is O(n).

## Track the furthest last position

Those reads keep asking whether a value on the left comes back later. Its last position answers that, for every gap at once.

The picture below shows what a repeated value does. It ties together everything from its first copy to its last.

<figure data-figure="spans"></figure>

A piece can end at a position only when no value up to there has a copy further right.

So walk the array once and record each value's last position in a hash map, a table that finds an entry by its key. Here the key is the value. Then walk again and keep `reach`, the furthest last position of any value passed. When the walk stands on `reach`, a piece can end there, so add one to `spots`.

The picture below runs this on the same array. Watch position 2. No 7 comes later, yet a piece still can't end there, because a 9 does.

<figure data-figure="sweep"></figure>

The last position of the array always counts as a spot, but there is no gap after it. So there are `spots - 1` free gaps, and the answer is 2 raised to `spots - 1`, modulo 1000000007.

### Why the count is right

While the walk is before `reach`, a value already passed has a copy at `reach`. A cut there would split that value, so no good way has it. Where the walk meets `reach`, every value passed is finished. A cut there splits nothing, whatever the other cuts are. So the good ways are exactly the choices of cut or join at the free gaps.

### Three near misses

- **Looking only at the value beside the cut.** On `[4, 9, 4, 6, 9, 2]`, no 4 comes after position 2, but the first 9 still has a partner at 4. This mistake returns 8, and the answer is 2.
- **Counting the end of the array as a gap.** Using `spots` in place of `spots - 1` returns 2 for `[1]`. The answer is 1.
- **Letting the product grow.** With 100,000 different values the count has over 30,000 digits. In C++ or Java it overflows unless you take the remainder after each doubling. JavaScript loses exact digits above 2^53.

### Cost

Two walks and at most `n` doublings take O(n) time. The table holds one entry for each different value, so the space is O(n).
