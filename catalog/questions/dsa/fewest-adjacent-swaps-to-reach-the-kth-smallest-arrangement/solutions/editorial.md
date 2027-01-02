## List every arrangement, then search by swaps

The question hides the target. We have to find it first, and only then count the swaps that reach it.

Both halves can be done by listing. Make every different arrangement and sort them. Then count the ones larger than `num` until the count is `k`. The picture below does this on the third example.

<figure data-figure="list-and-count"></figure>

For the swaps, start from `num` alone. In each round, take every arrangement from the last round and make each possible swap of two neighbours. Keep only the results we haven't seen before. Watch for the target in the picture below.

<figure data-figure="swap-rounds"></figure>

Each round is one more swap, so the first round that holds the target gives the fewest. This kind of search is called breadth-first search.

It is correct, but it lists far too much. A string of `n` different digits has n! arrangements, and 10 digits already give over three million. Listing them takes O(n! × n) space. Sorting them, with up to `n` digits to compare each time, takes O(n! × n² log n) time.

## Step k times, then bring digits forward

Neither half needs the list. We can jump straight from one arrangement to the next larger one, and we can work out the swaps place by place.

### Find the target

The first place that differs decides which arrangement is larger. So the next larger one keeps as much of the front as it can. This is the next permutation:

1. From the right, find the first digit with a larger digit straight after it. Call its place `i`.
2. Swap it with the smallest larger digit after it. That digit is the first larger one from the right end.
3. The tail after `i` still never rises, so it is in its largest order. Turn it round to get its smallest.

Doing this `k` times gives the target. The picture below makes the four steps the third example needs.

<figure data-figure="step-up"></figure>

Repeated digits need no extra work. Every step goes strictly up, so no arrangement is counted twice.

### Count the swaps

Now fill the places from the left. Each place needs one digit. Bring the nearest copy forward, and every digit it passes costs one swap.

<figure data-figure="bring-forward"></figure>

### Why nothing cheaper exists

One swap changes the order of a single pair of digits. When a digit comes forward, every digit it passes must end up after it. Each of those pairs needs a swap of its own, so the count can't go lower.

That holds only for the nearest copy. A far copy also passes a digit equal to itself, and such a swap changes nothing. The picture below shows this on `num = "1123"` with `k = 2`.

<figure data-figure="far-copy"></figure>

Count each move in the row as it is now. Adding up how far every digit ends from its start doesn't work, and neither does half of that. On the first example the digits end 4 places from home in all, but the answer is 3.

### Cost

One step to the next arrangement reads the digits a few times, so `k` steps take O(k × n). Filling the places takes up to `n` moves of up to `n` swaps each, which is O(n²). The total is O(k × n + n²) time. The two working copies of the digits take O(n) space.
