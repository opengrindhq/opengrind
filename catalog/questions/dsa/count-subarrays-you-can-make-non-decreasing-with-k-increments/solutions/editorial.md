## Walk right from every start

A value you raise becomes the bar for every value after it. So the cost of a subarray is more than the drops between neighbours.

Take `[6, 4, 3]`. The 4 must reach 6, which costs 2. The 3 must reach 6 as well, not 4, which costs 3. The total is 5.

In general, each value must reach the highest value before it in the subarray, or stay where it is if it is already higher. Nothing cheaper works, and raising it further only makes later values dearer.

So fix a start and walk right. Track the highest value and the cost so far. A longer subarray never costs less, so stop as soon as the cost passes `k`.

The picture below runs this on `nums = [6, 4, 3, 1, 5]` with `k = 3`. Watch the orange above the values: it shows how far they rise, and it adds up to the cost.

<figure data-figure="every-start"></figure>

It is correct, because every subarray is either priced or longer than one that failed. But when most subarrays fit the budget, no walk stops early. With 100,000 values that is about 5 billion steps: O(n²) time and O(1) space.

## Slide one window, and price it at once

The walks repeat work, because two facts settle many subarrays together.

- If a subarray fits the budget, so does every shorter one inside it. Removing a value from either end never raises the cost.
- If it is over budget, so is every longer one that contains it.

So keep one subarray, from `left` to `right`, and move `right` along one place at a time. While the subarray costs too much, move `left` along. Once it fits, every start from `left` to `right` counts. That is `right - left + 1` subarrays. This is a sliding window.

### Pricing a window without walking it

The cost is the raised heights added up, minus the values added up. Prefix sums give the values in one subtraction. The heights need one more list.

Start at position `i` and run to the end. The height is `nums[i]` until the next larger value, at position `stop`. From there on it is exactly what you get by starting at `stop`. So `chain[i] = nums[i] × (stop - i) + chain[stop]`.

<figure data-figure="highs"></figure>

One pass with a stack finds every next larger value. The stack holds the positions still waiting for one.

A window ends before the end of the list, so cut its heights at its highest value, at position `peak`:

- **Before the peak,** they add up to `chain[left] - chain[peak]`.
- **From the peak on,** every height is `nums[peak]`, so multiply it by the number of places.

To know the peak, keep a deque, a list you can shorten at both ends. It holds the positions that can still be the highest. A new value removes smaller ones from the back, since it outlasts them. Positions that `left` has passed leave from the front. The front is then the peak. This is a monotonic deque.

Now run it. Seven prices settle all fifteen subarrays.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` passes a start only when that start is already over budget. Every longer subarray from that start fails too, so it never needs another look.

The easy mistake is to add up only the drops between neighbours. On `nums = [5, 1, 3]` with `k = 5`, that gives 4, so the whole array seems to fit. The real cost is 4 + 2 = 6.

### Cost

`left` and `right` each move at most `n` places, and each price takes a few reads. Each position enters and leaves the stack and the deque at most once. That is O(n) time. The lists take O(n) space. The sums and the answer need 64-bit integers.
