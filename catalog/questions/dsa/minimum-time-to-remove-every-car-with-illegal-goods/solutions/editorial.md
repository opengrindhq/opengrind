## Price the left part and the right part

An illegal car costs 1 at an end and 2 in the middle. But a car only reaches the end when every car in front of it is gone, clean ones included. So the hard part is knowing how far to go in from each end.

Whatever order the moves come in, a plan has one shape. Some cars leave by the left end and some by the right, at 1 each. Every `1` still standing between them costs 2. The picture below builds such a plan for the fourth example, `01100101`.

<figure data-figure="one-plan"></figure>

The simplest way is to try every shape: each number of cars from the left with each number from the right. Even if the `1`s in between are counted instantly, 200,000 cars give about 20 billion pairs. That is O(n²) time, which is too slow.

The last step of the picture shows the way out. **Cut the train between the two ends, and neither part affects the other.** So we find the least time for every left part, then for every right part, and add them up at each cut.

### The left part

Take the first `i` cars, using only the left end. Look at the last of them, car `i`. There are two cases:

- **It leaves by the left end.** Then every car before it did too, so the cost is `i`.
- **It doesn't.** Then it costs 2 if it is a `1`, and nothing if it is clean. The cars before it keep their cheapest plan, which we already know.

The smaller of the two is the answer for `i` cars. Building each answer from the one before it like this is called dynamic programming.

In the picture below, watch the third car. Paying for each `1` would cost 4. Taking all three cars from the end costs 3, even though one of them is clean.

<figure data-figure="left-part"></figure>

### The right part

The right part works the same way, from the other end. In the code, the last `j` cars start at index `n - j`, so that is the car each step adds.

<figure data-figure="right-part"></figure>

### Every cut

A cut after `cut` cars leaves `n - cut` cars on the right. Add the two times and keep the lowest total.

<figure data-figure="every-cut"></figure>

The totals start at 7 and drop to 6 at the third car. The third car adds only 1 to the left part, because the whole part now leaves by the left end. Moving it took 2 off the right part. The total stays at 6 up to the cut after car 7. The last cut is 7 again: car 8 costs 1 in the right part, but 2 in the left.

### Why nothing is missed

Take the best plan and cut it anywhere between its left end cars and its right end cars. Each side is one of the plans we priced, so our total for that cut is no higher. It is no lower either, because every total comes from a plan we can really carry out.

The near-miss is to pay 2 for every `1` and never take a whole end. On `0001` that returns 2. The last car stands at the right end, so the answer is 1.

### Cost

Each of the three loops visits every car or cut once and does constant work. The time is O(n). The two lists hold `n + 1` numbers each, so the space is O(n).
