## Check every cut

Once a list is cut, sorting a piece can't move a value into another piece. So a cut in the wrong place spoils the result. We need to know which places are safe.

The picture below cuts one list in two places. After position 1, the 4 is stuck in front of the smaller 3. After position 2, nothing on the left is bigger than anything on the right.

<figure data-figure="one-cut"></figure>

That is the whole rule. A cut fails when some value on its left is bigger than some value on its right. Two values are enough to tell: the largest on the left and the smallest on the right. If the largest is no bigger than the smallest, the cut is safe.

The rule never mentions the other cuts, so each place can be tested on its own. The end of the list always counts, because the last piece ends there.

The picture below tests each position of the same list. Watch the grid at the bottom, which shows how many values each test reads.

<figure data-figure="each-cut"></figure>

Every test reads the whole list again. For `n` values that is `n × n` reads, so the time is O(n²). It keeps only a few numbers, so the space is O(1). At 2,000 values that is 4 million reads, which passes here. A list of 100,000 values would need 10 billion.

## Largest so far against smallest after

The tests repeat almost all of their work. Moving the cut one place right adds one value to the left part and takes one from the right part.

The largest on the left is easy to keep. Walk from the left and compare each new value with the largest so far.

The smallest on the right can't be kept that way, because values leave the right part as we walk. But it can be worked out before the walk, from the other end. The smallest value from position `i` on is either `arr[i]` or the smallest from position `i + 1` on.

The picture below fills that row for the same list. Watch each box use only the box after it.

<figure data-figure="from-right"></figure>

Now both numbers are ready at every cut. The next picture walks the list once. The largest so far is named over the blue part, and the smallest to its right is the orange box.

Watch positions 1 and 2. At position 1, the 2 is no problem, but the 4 before it still is. At position 2, the two numbers are both 4, and the cut is safe.

<figure data-figure="walk"></figure>

The largest value so far is called a prefix maximum. The smallest value from a position to the end is a suffix minimum.

### Why this is the most pieces

A failed cut can't be in any answer, because it leaves a bigger value in front of a smaller one. All the safe cuts can be made together. No value in one piece is bigger than a value in a later piece, so the sorted pieces join in order. The walk makes every cut that is allowed.

### Three near misses

- **Asking for strictly smaller.** Equal values may sit on both sides of a cut. On `[5, 5, 5]` a strict test returns 1, but the answer is 3.
- **Counting values already in their final place.** On `[1, 3, 2, 4]` only the 1 and the 4 are, which gives 2. The answer is 3: `[1]`, `[3, 2]` and `[4]`.
- **Comparing the largest so far with the sorted list.** At each position, this checks whether the largest so far equals the sorted value there. On `[2, 2, 1, 1]` they are equal at the last two positions, which gives 2. But both 1s are at the end, so no cut inside the list is safe. The answer is 1.

### Cost

One pass fills the row and one pass counts the cuts. Each does constant work for a value, so the time is O(n). The row holds `n + 1` numbers, so the space is O(n).
