## Try every window

A longer window counts more values, but each new value may lower the smallest one. So neither the shortest window nor the longest is sure to win.

The simplest way is to measure them all. A good window starts at `k` or before it, and ends at `k` or after it. Fix a start, move the end to the right, and keep the smallest value as you go. The score is that value times the length.

The picture below runs this on the fourth example. The grid beside the values has a cell for every good window: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-window"></figure>

It is correct, because no good window is skipped. But 100,000 values with `k` in the middle make about 2.5 billion windows. That is O(n²) time and O(1) space, which is too slow.

## Widen toward the taller neighbour

Start with position `k` alone. To grow, the window must take in the value just left of it or the one just right of it. Which should come first?

The picture below tries it on the fourth example. The window holds 4 and 5, and its neighbours are 1 and 2.

<figure data-figure="two-neighbours"></figure>

Suppose a window takes in the lower neighbour and stops before the higher one. Its smallest value is already no more than the lower one. So adding the higher neighbour costs nothing, and the window gets longer. **A window that stops there always loses to a longer one.**

So take in the higher neighbour, measure the new window, and repeat. If the two are equal, either will do. If one side has run out, take from the other. Making the best-looking local choice each time is called greedy.

The picture below walks the whole example. Watch the grid: a blue cell is a window measured, and a crossed cell is one that can't win. Here 7 measurements settle all 16 windows.

<figure data-figure="widen"></figure>

### Why nothing is missed

Every good window ends up either measured or crossed out. A crossed-out window always has a longer one that scores more, and the larger of the two is still open. So the best window is never crossed out, and the walk must measure it.

### Don't stop at a drop

A score can fall and then rise again. In the example it goes from 8 to 6, then climbs to 10. So keep going until the window is the whole list.

Stopping when both neighbours are lower than the smallest value fails on `nums = [4, 6, 3, 9, 9, 9]` with `k = 1`. It returns 6, but the whole list scores 3 × 6 = 18.

Finishing the left side before the right fails too. On `nums = [1, 2, 2]` with `k = 1`, it takes in the 1 too early and returns 3. The answer is 4.

### Cost

Each step takes in one value, so there are `n - 1` steps. Each does constant work, which makes O(n) time. We store only the two ends, the smallest value and the best score: O(1) space.
