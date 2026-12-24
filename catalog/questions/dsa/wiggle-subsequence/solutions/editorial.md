## Best zigzag ending at each value

A zigzag may skip values, so nothing in the list says which ones belong to it. Trying every choice doubles the work with each value.

But every zigzag ends at some value, and its last step was a rise or a fall. That is all the next value needs to know. So give each value two lengths:

- `up`: the longest zigzag that ends here with a rise.
- `down`: the longest zigzag that ends here with a fall.

A value alone starts both at 1. A rise to `nums[i]` comes from an earlier, smaller value `nums[j]`. It must follow a fall, so it gives `down[j] + 1`. A fall comes from an earlier, bigger value and gives `up[j] + 1`. Keep the best of each.

The picture below fills both rows for the fourth example. Watch which row the colours sit in: a rise builds on `down`, and a fall builds on `up`. The equal 5 stays uncoloured, because it can't come just before another 5.

<figure data-figure="ending-here"></figure>

The answer is the largest number in the two rows. Each value looks back at every earlier one, about 500,000 pairs for 1,000 values. That is O(n²) time, and O(n) space for the two rows. It is fast enough here, but most of that looking back is wasted.

## Count the turns

Think of the list as a line going up and down. While it climbs, a zigzag can use only one rise. So of all the values in a climb, one end is enough, and the highest is the best end. Any later value below a lower one is below the highest too. A fall works the same way, with the lowest value.

So one value is kept wherever the line turns, plus the two ends. We no longer look back at every value. The step from the neighbour is enough:

- **Up:** `up = down + 1`.
- **Down:** `down = up + 1`.
- **Flat:** nothing changes.

Here `up` and `down` are the longest zigzags so far, wherever they end. The picture below walks the same example. Watch the value just before each step: it turns green when the line turns after it, and is crossed out when it doesn't.

<figure data-figure="turns"></figure>

Four values are left, 4, 9, 2 and 6, and the answer is 4. This is a greedy method: it settles each value once and never goes back.

### Why it is right

The kept values always form a real zigzag, so the count is never too high. It is never too low either. Between two turns the line only climbs or only falls, apart from flat steps. Two rises of a zigzag need a fall between them, so one climb can't supply both. That leaves at most one step for each climb or fall, and the walk counts exactly one.

### The traps

A flat step is not a turn. The picture below runs code that counts it as one, on `[1, 5, 5, 9]`. The line only ever goes up, so the answer is 2, but this code returns 4.

<figure data-figure="flat-steps"></figure>

Nor should the code assume the first step goes up. On `[4, 6, 9]` that code never counts the rise, and returns 1 instead of 2. Starting `up` and `down` both at 1 lets the first real step go either way.

### The cost

The walk does constant work at each value, so the time is O(n). It keeps only a few numbers, so the space is O(1).
