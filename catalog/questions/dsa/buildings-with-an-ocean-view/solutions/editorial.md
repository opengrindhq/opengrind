## Check every building to the right

A building that is taller than its neighbour may still be blocked, by a taller one far down the row. So looking next door is not enough.

The simplest way is to look at all of them. For each building, go through the buildings to its right in order. Stop at the first one that is at least as tall, because it blocks the view. If there is none, keep the building's position.

The picture below does this on the fourth example. Its grid has a cell for every pair of buildings, and each step fills one row.

<figure data-figure="check-each"></figure>

This is correct, because a building is kept only after everything to its right turned out shorter.

But look at row 0. A building with a view has to look all the way to the end. If the heights fall from left to right, every building does that. For 100,000 buildings that is about 5 billion looks. So this is O(n²) time, which is too slow. The list of positions takes O(n) space.

## Scan from the right, keeping the tallest so far

**A building that rises above the tallest one to its right rises above all of them. One that doesn't is blocked by that tallest one.** So each building needs a single comparison.

How do we know the tallest one to the right? Walk from the last building to the first and remember the tallest height passed so far. It starts at 0, so the last building always has a view.

At each building, compare its height with that number. If it is taller, collect its position and make its height the new tallest. If not, move on. This remembered number is called a running maximum.

In the picture below, the shading reaches the height to clear. Watch for the buildings that rise above it.

<figure data-figure="clear-the-tallest"></figure>

We walk from right to left, so the positions come out from largest to smallest. Reverse the list at the end.

### Why nothing is missed

When we reach a building, we have passed everything to its right and nothing else. So the number we remember is exactly the height it has to clear.

The last picture runs the same code beside the grid of pairs. Each row has one coloured cell at most, and every other pair in it is crossed out.

<figure data-figure="skipped-pairs"></figure>

Three slips break this:

- **Looking only at the next building.** On `[3, 1, 4]`, building 0 is taller than building 1, but building 2 blocks it. The answer is `[2]`.
- **Counting an equal height as a view.** Writing `>=` in place of `>` keeps both buildings of `[4, 4]`. Only building 1 has a view.
- **Forgetting to reverse.** On `[9, 2]` the walk collects 1, then 0. The answer is `[0, 1]`.

### Cost

Each building is visited once and compared once, and reversing the list takes at most `n` more steps. So this is O(n) time. The list of positions can hold every building, so it is O(n) space. Besides that list, we keep only one number and the current position.
