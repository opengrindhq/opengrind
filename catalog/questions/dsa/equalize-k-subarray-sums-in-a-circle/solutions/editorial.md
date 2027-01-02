## Follow the jumps and try every value

Every element sits in many windows, so one change moves many sums at once. It is hard to see which changes help.

So compare just two neighbouring windows. The picture below slides a window one place.

<figure data-figure="one-slide"></figure>

The value that leaves and the value that enters are `k` places apart. The sums match only if those two end up equal. This holds at every position, so each value must equal the one `k` places later, round the circle.

Now follow that rule. Start at a position and jump `k` places at a time until you are back. All the positions you reached must end with one value, so they form a group. The picture below walks the last example, `arr = [5, 1, 9, 2, 6, 8]` with `k = 4`. Watch the jumps pass the start of the circle and still close.

<figure data-figure="follow-jumps"></figure>

No jump joins two groups, so each group can be fixed on its own. What is left is a smaller question: which one value should a group move to?

The simplest way is to try each value the group already has. Nothing in between can beat them all. As the target moves from one value up to the next, the cost changes by the same amount at every step. So one of the two ends is at least as cheap.

<figure data-figure="try-targets"></figure>

This is correct, but a group can hold every position, as it does when `k = 1`. Pricing 100,000 targets against 100,000 values takes 10 billion steps. That is O(n²) time in the worst case, and O(n) space.

## Group the positions and pay to the median

Look at the prices again. In both groups the cheapest target was the middle value. That is no accident.

Sort a group and take its smallest and largest values. Any target between them costs the pair exactly the distance from one to the other. A target outside costs the pair more. The same is true of the next pair in, and the next. The middle value lies between the two ends of every pair, so no target can beat it. The middle value of a sorted list is called the median.

The groups have a shortcut too. Jumps of `k` round `n` positions reach every position that is `gcd(n, k)` apart, and no others. The gcd, or greatest common divisor, is the largest number that divides both. So position `i` belongs to the group `i mod gcd(n, k)`, and no walk is needed.

The picture below runs this on the same example. The green value is the target. Watch what the two ends pay together.

<figure data-figure="pay-to-middle"></figure>

### Why it's correct

Equal sums force each group to hold one value. The reverse is true as well: once every group does, each slide swaps two equal values, so every sum is the same. The groups share no positions, so the cheapest total is the sum of the cheapest groups. A group with an even number of values has two middle ones, and both cost the same.

Three slips come close:

- **The average as the target.** On `[1, 1, 10]` with `k = 1`, the average is 4 and costs 12. The median is 1 and costs 9.
- **`k` groups instead of `gcd(n, k)`.** On the last example this misses that the jumps wrap round, and returns 8. The answer is 11.
- **A total that is too small to hold the sum.** With 100,000 values up to a billion, the total passes 32 bits.

### Cost

Each position is in one group, and the groups are sorted one at a time. Sorting them all takes O(n log n) time at most. The copy of a group holds up to `n` values, so it is O(n) space.
