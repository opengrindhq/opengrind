## Shrink the largest gap one step at a time

You have a fixed number of steps and many gaps. Which gap should each step go to?

First, the two budgets are really one. Take a pair of 8 and 2. Lowering the 8 closes the gap by 1, and so does raising the 2. So a step on either list can shrink any gap, and we have `k1 + k2` steps in all.

Now ask what one step is worth. Shrinking a gap from 4 to 3 takes 16 − 9 = 7 off the total. From 6 to 5 takes 36 − 25 = 11. The larger the gap, the more a step saves.

The picture below draws each gap of the second example as a row of boxes. Each box holds what removing it saves. Watch which boxes are gone at the end.

<figure data-figure="one-by-one"></figure>

Boxes leave a row from the right, and the right end is always the row's largest. So the end box of the largest gap is the largest box left anywhere. Taking it each time removes the most valuable boxes there are, and no other choice can save more.

To find the largest gap fast, keep the gaps in a max-heap, a structure that hands out its largest item first. Take the top gap, shrink it by 1 and put it back. Stop when the steps run out or the largest gap is 0. Python's heap hands out the smallest item, so the Python code stores negative gaps.

Building the heap takes O(n). Each of the K steps then takes O(log n), so the time is O(n + K log n), with O(n) space. But K can reach two billion, which is too slow.

## Search for the level the steps can reach

Look at the last picture again. Everything past the fourth column is gone, and one box in the fourth column. The steps cut the tall gaps down to one shared level, and the step left over took one more.

So we don't need the order of the steps. We need the lowest level we can pay for. Cutting down to a level costs the sum of `gap - level` over the gaps above it.

A higher level never costs more, because no extra boxes lie past it. So one count settles a whole side:

- If we can pay for `mid`, no higher level is the lowest. Move `high` onto `mid`.
- If we can't, no lower level will do either. Move `low` to `mid + 1`.

Halving a range of possible answers like this is binary search on the answer. The picture below runs it on the same example.

<figure data-figure="halve-levels"></figure>

Level 0 is checked before the search. If the steps can clear every gap, the answer is 0 at once.

### Adding up

Gaps below the level keep their squares. All the others end at the level, except that each step left over takes one of them down by 1 more.

<figure data-figure="add-up"></figure>

### Why it's correct

The search gives the same gaps as the slow method, without walking there. There are always enough gaps at the level for the steps left over. Suppose there were a step for each of them. Then they could all drop by 1, and the search would have found that lower level.

### Traps

Don't forget the steps left over. In `steps-left-over-at-level`, two gaps of 5 share 3 steps. The level is 4, and stopping there gives 32. The step left over makes the gaps 3 and 4, for 25.

Use 64-bit numbers. One gap of 100,000 already squares to 10 billion.

### Cost

The search halves a range as large as the largest gap V, so it takes about 17 rounds for 100,000. Each round reads every gap once. That is O(n log V) time. The list of gaps takes O(n) space.
