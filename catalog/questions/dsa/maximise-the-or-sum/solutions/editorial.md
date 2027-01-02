## Find the best score for every length

The two runs must have the same length, but nobody tells us which length is best. Each array wants its own best run, and the two may sit at different positions.

So try every length. Once a length is fixed, the two arrays don't affect each other. Take the largest OR of that length in `arr1`, take the largest in `arr2`, and add them.

We don't need to OR each run from scratch. Fix a start and move the end one place at a time. Each move ORs in one more number.

The picture below runs this on the fourth example. Each step measures one run in each array and updates the blue column. Watch the bottom row, the score for each length.

<figure data-figure="every-length"></figure>

It is correct, because every length and every run is measured. But 100,000 numbers have about 5 billion runs in each array. That is O(n²) time, and O(n) space for the three rows. It is too slow.

Look at the bottom row again when the run ends. It says 12, 16, 18, 18. A longer length never scored less. Is that luck?

## Take the whole of each array

It isn't luck. OR can turn a 1 on, but it can never turn one off. So when a run takes in one more number, its OR grows or stays the same.

The picture below starts from two short runs, then stretches both to the full length.

<figure data-figure="stretch"></figure>

Every 1 the short runs had is still there, and each run gained one more. Any other pair can be stretched in the same way. Both arrays have length `n`, so the two full runs always match in length.

So the search is over before it starts. OR all of `arr1`, OR all of `arr2`, and add the two. The picture below does that, one position at a time.

<figure data-figure="whole-arrays"></figure>

### Why nothing is missed

Take the best pair of runs, whatever it is. Stretch both to the full length. Neither OR can drop, so the score is at least as large. That makes the full length a best choice every time. A shorter pair can tie, as length 3 does here, but it can't win.

One tempting shortcut is to add the largest number of each array. That counts only runs of length 1. On `arr1 = [1, 2]` and `arr2 = [1, 2]` it gives 2 + 2 = 4. The OR of 1 and 2 is 3, so the answer is 3 + 3 = 6.

Keep the two ORs apart, too. The score adds them, so a 1 that both arrays have counts twice.

### Cost

Each number is read once, so this takes O(n) time. Only `a` and `b` are kept, so it takes O(1) space.
