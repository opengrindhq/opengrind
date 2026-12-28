## Compare every pair of positions

Each total depends on where every equal value sits. When a value repeats often, there are far too many pairs to add one by one.

The simplest way does add them one by one. Take a position `i`, read the whole list, and add `|i - j|` for every `j` with the same value. The distance from `i` to itself is 0, so leaving it in does no harm.

The picture below runs this on `[7, 9, 9, 6, 9, 7]`. Position `j` fills `j` squares of its row, its steps from the start of the list. So the distance between two positions is a run of squares you can count.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 100,000 positions mean 10 billion reads. That is O(n²) time, which is too slow. Beyond the answer, it needs O(1) space.

## Group the positions by value and keep running sums

Two things waste time: reading positions that hold other values, and counting the same squares again for each answer.

### Put equal values together

The first is easy to fix. One pass over the list collects the positions of each value in a hash map. Watch the order inside each group.

<figure data-figure="group-positions"></figure>

We read from left to right, so every group is already in increasing order. For a position `i` in a group, the ones passed are smaller and the ones still ahead are larger. So we know the sign of every difference, and each side can be added up in one go.

### Replace counting with a block and a sum

- **Passed:** `p` positions come before `i` in its group. Their total distance is `p × i` minus their sum.
- **Ahead:** the total distance is the sum of the positions ahead, minus how many there are times `i`.

We carry the sum of the positions passed along the group. The sum ahead is what remains of the group's total once the passed sum and `i` are taken out. A running sum like this is called a prefix sum.

The picture below walks one group at a time. The rows passed fill only the grey part of their block, and the blue squares are what's missing. The rows ahead fill all of theirs, in grey, and the orange squares are what's left over.

<figure data-figure="two-blocks"></figure>

The answers are the same six as before, but no squares were counted.

### Why it's correct

Every other position with the same value is either passed or ahead, so each distance is added exactly once. A value that appears once has nothing on either side, and its total is 0.

Three slips are close to this code:

- **Only looking back.** On `[5, 9, 5]` the first 5 has nothing before it, but the other 5 is two steps ahead. The answer is `[2, 0, 2]`, not `[0, 0, 2]`.
- **Adding `i` to the passed sum too early.** That sum must hold only the positions before `i`. On `[11, 11]` the early version returns `[1, -1]`, but the answer is `[1, 1]`.
- **Totals in 32 bits.** If 100,000 positions all hold one value, the first total is about 5 billion. Use a 64-bit type for the sums and the products too.

### Cost

One pass builds the groups. The groups hold each position once, so walking them all is one more pass with a few sums at each position. That is O(n) time on average, with a hash map. The groups take O(n) space.
