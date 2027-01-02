## Try every drop position

We know that one reading may be missing, but not which one, or from which sensor.

So suspect one sensor at a time. If sensor 1 is faulty, it shows sensor 2's list with one reading taken out. Its last reading can be anything, so we never compare it.

The simplest way is to try every position `k`. Drop reading `k` from the other list and compare what is left with the suspect. If any `k` matches, this sensor could be the faulty one. Then swap the roles.

The picture below runs this on the fourth example. Each row of the grid is one drop position. Sensor 1 fits at the second row. Sensor 2 fits at none.

<figure data-figure="every-drop"></figure>

It is correct, because it tries every position for both sensors. But each of the `n` rows can take `n` comparisons. Two equal lists of 100,000 readings need about 10 billion across the two sensors, because each row matches up to its drop. That is O(n²) time and O(1) space, which is too slow.

## Find the first disagreement and check the shift

The rows of that grid share most of their cells. In each row, a reading before the drop sits in its own place. A reading after the drop has moved one place left. So every row that drops later than a position has the same reading there, and one mismatch rules them all out.

The picture below tints the readings still in place. Watch one mismatch among them remove the last row, and one mismatch among the moved readings remove the first.

<figure data-figure="two-limits"></figure>

That gives two limits on the drop:

- **The latest drop.** Walk from the front while `a[i] == b[i]`, where `a` is the suspect and `b` the other list. Call the first index that differs `first`. The drop is at `first` or earlier.
- **The earliest drop.** Walk back from the second-to-last reading while `a[j] == b[j + 1]`. Call the place it stops `t`. The drop is at `t` or later.

The suspect could be the faulty one exactly when `t <= first`. Two walks replace the whole grid.

The picture below makes both walks for sensor 1, then for sensor 2. For the second walk, the other list is drawn one place left, so readings that should match face each other. The row at the bottom holds the readings it could have dropped. Each walk crosses out what it rules out.

<figure data-figure="two-walks"></figure>

Sensor 1 keeps positions 1 and 2, because dropping either 7 gives the same list. Sensor 2 keeps none. Only sensor 1 fits, so the answer is 1.

### Why nothing is missed

Take any position from `t` to `first`. Every reading before it matches straight across, and every reading from it on matches one place apart. So a drop there explains the suspect. Any position outside those limits has a mismatch we have seen.

If the lists never differ, `first` is `n`, and the front walk rules out nothing.

### When both sensors fit

One sensor fitting is not enough to name it. Two equal lists are the plainest case: each sensor may have dropped its last reading, so the answer is -1.

Lists that differ can do this too. The picture below runs `[0, 5, 0]` and `[0, 0, 5]`. Each sensor keeps at least one drop position. Naming a sensor at the first match would return 1, but the answer is -1.

<figure data-figure="both-fit"></figure>

### Cost

Each walk reads at most `n` pairs, and there are two walks for each sensor. That is O(n) time. Only a few positions are stored, so it is O(1) space.
