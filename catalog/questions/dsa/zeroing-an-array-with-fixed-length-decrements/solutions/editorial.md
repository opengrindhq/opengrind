## Lower each block as the scan reaches it

A block that lowers one element also lowers its neighbours. Blocks may overlap anywhere, so trying every mix of moves is hopeless. We need a place where there is no choice.

That place is the left end. Only one block covers position 0: the block that starts there. So if `nums[0]` is 2, that block must be used exactly twice.

Now position 0 is settled, and that block can't be used again. For position 1, the only block still free is the one starting at 1. So the same argument works for every position, from left to right.

The picture below walks the last example. Each row writes the blocks starting at one position over the elements they lower. Look down the current column. The blue cells are what earlier blocks already take away, and whatever is missing must start here.

<figure data-figure="columns-add-up"></figure>

### Two ways to fail

The blocks already over a position may add up to more than its number. No move raises an element, so there is no way back. The second example, below, ends like that.

<figure data-figure="too-many"></figure>

The other way is to run out of room. If blocks must start at `i` but `i + k > n`, they would stick out past the end. The picture below shows it on five threes with `k = 2`.

<figure data-figure="no-room"></figure>

### Why the answer is right

We never choose anything. Each position fixes how many blocks start there, given the ones before it. The order of moves doesn't matter, only how often each block is used. So at most one set of moves can work, and this walk finds it. If the walk gets stuck, no set works.

### Stop adding up columns

Lowering `k` elements for every start is slow. With 100,000 elements and `k = 50,000`, it can take over 2 billion subtractions. Adding up a whole column at each position costs just as much.

But from one position to the next, the blocks over us change in only two ways. Some may start here, and some may have just stopped. So carry one count, `cur`, and leave a note in `ends` wherever blocks stop. In the picture below, watch each blue note. It turns orange `k` places later, when we reach it.

<figure data-figure="carry-count"></figure>

At position `i`, the code does this:

1. Take off the blocks that stop here: `covering = cur - ends[i]`.
2. Work out what is missing: `need = nums[i] - covering`. Below zero, return `false`.
3. If `need` is above zero, return `false` when `i + k > n`. Otherwise add `need` to `ends[i + k]`.
4. Carry `covering + need` on to the next position.

Storing only where a running count changes, instead of the count at every position, is called a difference array.

### Two easy mistakes

A block may end exactly on the last element. On `nums = [1, 1]` with `k = 2`, the block starts at 0, and `0 + 2` equals `n`. Testing `i + k >= n` would return `false`, but one move does it.

Blocks must also stop counting. On `nums = [2, 2, 2, 0]` with `k = 3`, two blocks cover the first three elements. If they still counted at position 3, the 0 there would look lowered too far. The answer is `true`.

### Cost

Each position takes a few constant steps, so the time is O(n). The notes take O(n) space.
