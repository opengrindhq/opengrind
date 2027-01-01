## Make the swaps and count them

Two values have to reach opposite ends, and every swap moves two entries at once. So it isn't clear how many swaps the two trips take together.

The simplest way is to make the trips. Copy the list. While the 1 isn't first, find it and swap it with the entry on its left. Then, while `n` isn't last, find it and swap it with the entry on its right. Count each swap.

The picture below runs this on the second example. Each row is the list after one more swap. Follow the 1 in blue and the 4 in orange, and watch the swap where they pass each other.

<figure data-figure="every-swap"></figure>

The 1 had two places to go, and the 4 had three. That sounds like five swaps, but the run made four. One swap moved both the right way.

Each trip is at most `n - 1` swaps, and before each swap we search the list again. That makes O(n²) time. The copy takes O(n) space. We only want a number, though, so we shouldn't have to move anything.

## Count the moves to each end

Think about which pairs must swap. The 1 has to get past every entry before it. It can only pass an entry by swapping with it. In the same way, `n` has to swap with every entry after it.

So the 1 needs one swap for each place before it, and `n` needs one for each place after it. Add the two counts. Only one pair can be in both counts: the 1 and `n` themselves. That happens when the 1 starts after `n`. **One swap moves them both, so take one off.**

The picture below counts on the same example. Each colored cell is a swap that must happen. Watch what happens to the two green cells.

<figure data-figure="count-pairs"></figure>

When the 1 starts before `n`, their paths never cross. The next picture shows such a list, where nothing comes off.

<figure data-figure="no-shared-pair"></figure>

### Why it can't be fewer

One swap changes the order of one pair only. Every pair we counted starts in the wrong order, so each needs a swap of its own. That means no plan can use fewer. The run above uses exactly that many, so the count is the answer.

Forgetting the shared pair is the usual mistake. On `nums = [3, 5, 1, 2, 4]`, the two counts are 2 and 3. Their sum is 5, but the 1 starts after the 5, so the answer is 4.

### Cost

We look through the list to find the two positions, and the rest is one sum. That is O(n) time. We store a few numbers and no copy of the list, so it is O(1) space.
