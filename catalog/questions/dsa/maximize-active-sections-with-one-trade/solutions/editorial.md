## Make every trade

A trade turns `1`s off before it turns `0`s on. So it isn't clear which trade wins the most, or whether it wins anything at all.

The simplest way is to make them all. Turn off one run of `1`s in a copy of the string. Then fill the longest run of `0`s in the copy, and count the `1`s. Do this for each run of `1`s that has a `0` on both sides.

Any run of `0`s may be filled. Each one ends at a `1`, or at one of the imagined `1`s outside the string. So the longest is always allowed, and always the best to fill.

The picture below makes both trades of the fourth example. Watch what happens to the run that was turned off.

<figure data-figure="every-trade"></figure>

This is correct, because no first step is skipped. But each trade reads the whole string again. A random string of 100,000 characters has about 25,000 runs of `1`s, which makes over 2 billion characters to read. The time is O(n²), and the copies take O(n) space. We need the worth of a trade without making it.

## Group into runs and pair the zero runs

Look again at the first trade in the picture. The run we turned off joined the `0`s on both sides. Filling that longer run brought the `1`s back, so they cost nothing. **The gain is the `0`s on the left plus the `0`s on the right.**

So we only need lengths. Split the string into runs and store each one's character and length. This is called run-length encoding. Then look at each run of `1`s that has a neighbour on both sides, and add the two lengths beside it. Keep the largest sum, and add it to the number of `1`s in the string.

The picture below does this on the same example. The green boxes are the two lengths being added.

<figure data-figure="pair-scan"></figure>

### Why nothing is missed

The second step could fill some other run of `0`s, as the second trade in the first picture did. That never beats our best gain. Between the two runs of `0`s there is another run of `1`s, right beside the one we filled. Start the trade with that run instead. It wins the same `0`s, wins more on its other side, and loses nothing.

If no run of `1`s has a `0` on both sides, no trade is possible. The best gain stays 0, and the answer is the number of `1`s already there.

### The traps

A run of `1`s at an end of the string has `0`s on one side at most. It can't be turned off. On `0011` the answer stays 2, and a version that trades the last run returns 4.

The longest single run of `0`s is not the gain either. On `1000010` it is 4 long, which would give 6. The trade that turns off the middle `1` wins the 4 on its left and the 1 on its right, so the answer is 7.

### Cost

One pass builds the runs, one counts the `1`s, and one looks at the runs. That is O(n) time. The list of runs takes O(n) space, since a string like `0101` has a run for every character.
