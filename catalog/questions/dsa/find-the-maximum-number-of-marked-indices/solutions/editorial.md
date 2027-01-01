## Try one more pair each time

A large value can be the partner of many smaller ones, but only once. So the hard part is choosing which small value gets which partner.

A natural first try sorts the values and pairs the smallest with the largest. The picture below runs it on example 4. Watch where the 14 goes.

<figure data-figure="ends-first"></figure>

The 2 takes the 14, though the 8 was big enough for it. Later the 6 needs at least 12, and nothing that large is left. We get 2 pairs, but 3 are possible.

So ask a smaller question: can we make `k` pairs? Use the `k` smallest values as the small ones and the `k` largest as their partners. Line both groups up in order, smallest with smallest, and check every column.

If this line-up fails, no other choice of `k` pairs works. Take any `k` pairs that do fit. Put their small values in order, and their partners in order, and match them up again. They still fit. Now swap in the `k` smallest values and the `k` largest. Each small value can only go down and each partner can only go up, so every column still fits.

The picture below tests one pair, then two, and stops at the first number that fails. If `k` pairs fail, a larger number fails too, because we could drop pairs from it to get `k`.

<figure data-figure="one-more-pair"></figure>

Testing `k` pairs takes about `k` steps, and `k` can reach half the list. With 100,000 values that can be 1.25 billion comparisons. It is O(n²) time in the worst case, and O(n) space for the sorted copy and the groups.

## Sort, then match small values with big ones

Each test starts again from nothing. We can find the best number of pairs in one walk instead.

There are at most `n / 2` pairs. So the small values we use always fit in the lower half of the sorted list, and the partners in the upper half. Take the partners from the smallest up. Compare each one with the smallest small value still waiting:

- **The partner is less than twice that value.** The others waiting are at least as large, so it suits none of them. Skip this partner.
- **The partner is large enough.** Pair them. Later partners are at least as large, so they suit the other small values at least as well.

In the picture below, the blue band is twice the waiting value. A partner must reach the top of it. Watch the grid: each step looks at one cell and crosses out the cells that no longer matter.

<figure data-figure="walk"></figure>

The grid has 16 cells, and we looked at 4. Taking the choice that is safe now, and never undoing it, is called a **greedy** algorithm. Moving two positions forward through the list is called **two pointers**.

### The traps

- **Asking for a strictly larger partner.** On `[3, 6]`, twice 3 is exactly 6, and that is allowed. The answer is 2, so the comparison is `<=`.
- **Letting the small position pass the middle.** With an odd length, the upper half has one partner more than the lower half has small values. On `[3, 6, 12, 13, 25]`, both small values are paired when we reach 25. Without the check `small < half`, 12 is used a second time and the code returns 6, for a list of 5.
- **Returning the number of pairs.** Each pair marks two indices, so return `2 * small`.

### Cost

Sorting takes O(n log n) time. The walk looks at each partner once, so it adds O(n). The sorted copy takes O(n) space.
