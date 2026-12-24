## Extend from every start

The substring can start at any position, and you don't know how far the budget will stretch from there until you add up the costs.

So try every start. Walk right from it, adding the cost of each letter, and stop when the total goes over `max_cost`. No cost is negative, so a longer substring from the same start can't get cheaper. Keep the longest one that fits.

The picture below runs this on `s = "aaaaaaaa"` and `t = "bbbdaaaa"` with a budget of 3. The grid has a cell for every substring, called a stretch in the pictures: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its longest substring. But each walk throws its total away, and the next one adds most of the same costs again. When the budget is large, 100,000 letters can take billions of additions. That is O(n²) time and O(1) space.

## Slide a window across the strings

The insight: when the total goes over the budget, most of it is still useful. Take away the cost of the leftmost letter, and you have the total of the substring without it. Nothing needs adding up again.

So keep a window, the positions from `left` to `right`, and one running total. Take in the next letter on the right. While the total is over the budget, drop the letter at `left`. Once it fits, compare the window's length with the best so far.

In the picture below, watch the letter that costs 3. It pushes the total to 6, and three letters leave, one after another, before the window fits again.

<figure data-figure="window"></figure>

A window that grows on the right and shrinks on the left like this is called a sliding window.

### Why nothing is missed

Both moves are safe because no cost is negative.

- **Dropping a start.** The substring from `left` to `right` is over the budget. Any longer one from the same start costs at least as much, so that start is finished.
- **Stopping as soon as the window fits.** Every later start with the same end gives a shorter substring, so none of them can beat this one.

So after each letter, the window is the longest substring ending there that fits. The best of those is the answer.

### The traps

When the total goes over, don't start again after the letter that did it. That letter may belong to the longest substring. The picture below makes this mistake on the same strings and returns 4, but the answer is 5.

<figure data-figure="restart"></figure>

One letter can also cost more than the whole budget. Then the window drops every letter, that one too, and `left` ends one place past `right`. The length is 0, which is right for an empty window, so this needs no special case. The picture below shows it on the first example.

<figure data-figure="too-dear"></figure>

Last, measure the window only after it fits. With `s = "aaaa"`, `t = "bbbb"` and a budget of 3, measuring first gives 4 instead of 3.

### Cost

There is a loop inside a loop, but `left` never moves back. Each letter comes into the window once and leaves at most once. That is at most `2n` moves, so the time is O(n). Only the two ends, the total and the best length are kept, so the space is O(1).
