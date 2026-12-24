## Walk forward from every starting pair

We don't know which numbers to keep, and we don't know the step either. The best run may skip numbers, and it may start anywhere.

But two numbers settle a lot. Once the first two numbers of a run are chosen, their difference is the step. From then on, only one value can come next.

So take every pair of positions as the start of a run. Walk forward from the second one and take each number that equals the value needed. Keep the longest run found.

The picture below does this on `[0, 2, 1, 2, 3]`. The blue numbers are the starting pair, and the green ones are taken by the walk. The grid keeps the length found from each pair.

<figure data-figure="every-pair"></figure>

It is correct, because every run of two or more starts with some pair. Taking the first match is safe too: equal values are the same to the run, and the earlier one leaves more of the list to walk.

Now look at the pair at positions 2 and 3. Its walk finds 3 numbers that the longer run had already passed through. The brute force keeps walking the ends of runs it has seen.

A list of 1000 numbers has about 500,000 pairs, and each walk can look at hundreds of numbers. That is O(n³) time, which is too slow, and O(1) space.

## Best run ending at each position, keyed by step

Turn the walk round. Stand on a number and ask how long a run can be when it ends here. That depends on the step, so keep one answer for each step.

Now let a new number follow an earlier one. Their difference is the step. The longest run that ends at the earlier number with that step is already known, so the new run is one longer. No walk is needed.

If the earlier number has no run with that step, the two numbers start one, of length 2.

In the picture below, each number has a column of boxes, one for each step. Each step of the picture joins the purple number to the blue one. Watch the row for step 1. An arrow shows a run being extended, from 2 to 3 and then to 4.

<figure data-figure="longest-here"></figure>

In the code, each position keeps its boxes in a hash map from step to length, so only steps that occur take space. Filling small answers and building on them like this is called dynamic programming.

### Why nothing is missed

Take any run and look at its last two numbers. The code joins that pair, and it reads the box of the first one for that step. That box already holds the longest run there, because positions are filled from left to right.

A box needs only the longest run. Any number that can extend a shorter run with the same step can extend the longest one too.

Two equal numbers earlier in the list give the same step, but perhaps different lengths. The last step of the picture shows it. The first 2 gives the box at position 4 a length of 2, and the second 2 raises it to 4. Keep the larger of the two. Code that keeps the first length it finds returns 3 on this list, not 4.

### Cost

Each pair of positions is joined once, with one read and one write of a hash map. That is O(n²) time. A position holds at most one box for each earlier position, so the space is O(n²).
