## Fill the largest corner pyramid, then add floor boxes

Stacking saves floor space, but a box can hold another only when all four of its sides are blocked. So the question is which shape on the floor lets the most boxes go on top.

Trying every shape is hopeless, even for a few dozen boxes. We need to know the best shape in advance.

### The best shape is a staircase in a corner

Put the boxes in a corner, so two walls block sides for free. The other sides need boxes. The picture below compares two shapes, each with six boxes on the floor.

<figure data-figure="which-shape"></figure>

The last box of each row is open, and so is the last box of each column. In a staircase the same boxes end both. No other shape has fewer open boxes, so none can hold more on top.

The layer above is then a smaller staircase, and the same reasoning works again. The picture below builds a full pile this way, from the top layer down.

<figure data-figure="one-pile"></figure>

The layers hold 1, 3 and 6 boxes. Layer 4 would hold 6 + 4 = 10. Only the bottom layer touches the floor.

### Grow the pile while it fits

Keep sliding a wider layer underneath until one more would need more than `n` boxes. The picture below does this for 14 boxes. Watch the last row of the table: it is the size of a pile one layer taller.

<figure data-figure="grow-pile"></figure>

### Place the boxes that are left

The next spots are along the pile's edge, the diagonal just outside the bottom layer. The first spot takes only its own box. The second takes 2, because it blocks the last open side of a stack beside it. The third takes 3, and so on.

So each new floor box brings in one more box than the one before it. The picture below places the last four boxes. Watch how many boxes each spot has room for.

<figure data-figure="edge-spots"></figure>

The last box can't fill the third spot, but it still needs that spot. That gives 9 boxes on the floor.

### Why it's correct

Placing the largest pile and then its edge is a greedy choice: we take the best shape first and never undo it. It is safe because the edge grows into the next layer. With 4 spots, a full edge takes 1 + 2 + 3 + 4 = 10 boxes, exactly the size of layer 4. So the floor is always a staircase, or a staircase with part of one more diagonal. That shape holds the most boxes for its floor space, and we stop at the first floor count that can hold all `n`.

The easy slip is to forget the last few boxes. With `n = 6`, the pile takes 4 boxes and the first spot takes 1. The sixth box still needs a floor spot, so the answer is 5, not 4.

### Cost

A pile of `k` layers holds `k(k+1)(k+2)/6` boxes, which grows like `k³`. So the first loop runs about `n^(1/3)` times. The edge has at most `k + 1` spots, so the second loop is no longer. The time is O(n^(1/3)): for a billion boxes, the pile has only 1,816 layers. A few numbers are stored, so the space is O(1).
