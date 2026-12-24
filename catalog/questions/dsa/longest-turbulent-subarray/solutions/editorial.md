## Start a run at every element and extend it

A run can start anywhere, and nothing in the array says where the longest one begins.

So try every start. From each one, walk right while rises and falls take turns. Stop when two neighbours are equal, or when two steps in a row go the same way. Keep the longest run found.

The picture below does this on the fourth example, one start at a time. Watch the last rows of the grid.

<figure data-figure="every-start"></figure>

It is correct, because every start is tried. But the starts at positions 3 to 6 all walk the same steps to the end. When one zigzag fills an array of 40,000 values, that adds up to about 800 million steps. The time is O(n²) and the space is O(1). We need to use each step once.

## Track two running lengths in one pass

Look at a run from its end. Can the next value join it? That depends on one thing only: whether the run's last step was a rise or a fall. How it began doesn't matter.

So at each position, keep two lengths:

- `up`: the longest run ending here whose last step rose.
- `down`: the longest run ending here whose last step fell.

A value alone counts as 1 in both. Then each new value has three cases:

- **It rises.** A rise can only follow a fall, so `up = down + 1`. No run ending here last fell, so `down = 1`.
- **It falls.** The same with the roles swapped: `down = up + 1`, and `up = 1`.
- **It is equal.** No run can hold both values, so `up` and `down` go back to 1.

The picture below walks the same example. Watch the blue cells in the grid: while a run goes on, they switch rows at every step. When two rises come in a row, the old run is crossed out, and the new length builds on the 1 in the other row.

<figure data-figure="two-lengths"></figure>

The longest run is 5, 8, 4, 7, 2, so the answer is 5. Each length is built only from the one before it, which makes this a small dynamic programming solution.

### Why nothing is missed

Every run ends at some position, and its last step is a rise, a fall, or no step at all. At each position we hold the longest of each kind. So the longest run of all is counted where it ends.

A second rise in a row doesn't throw everything away. The two values of that step still make a run, so the length goes back to 2, not 1. In the example, the 5 that the old run ended on starts the longest one.

### The traps

An equal pair must set both lengths back to 1. The picture below runs code that leaves them alone, on `[2, 5, 5, 1]`. It returns 3, but the answer is 2.

<figure data-figure="carried-over"></figure>

It is also not enough for neighbours to differ. On `[2, 6, 9, 15, 20]` every pair differs, but the array only climbs, so the answer is 2 and not 5.

The order of the two updates matters as well. On a fall, `down` needs the old `up`. Set `up` back to 1 first, and `down` is never more than 2. On the first example, that code returns 3 instead of 4.

### The cost

The walk does constant work at each value, so the time is O(n). It keeps three numbers, so the space is O(1).

A sliding window works too: move its start whenever two neighbours are equal or a step repeats the last direction. The cost is the same.
