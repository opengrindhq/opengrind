## Check every earlier value in the chain

Changing one value can fix one comparison and break another. So which values should change?

The rule only compares values `k` places apart. Start at a position below `k` and keep jumping `k` places. The positions you land on form a **chain**, and there are `k` of them. The picture below follows both chains of the third example, where `k` is 2. Look for an arrow from one chain to the other: there is none.

<figure data-figure="chains"></figure>

So each chain is its own small problem: make it never go down, with the fewest changes.

Now count what stays, not what changes. The values left alone must never go down, in order. And that is enough. Set each changed value to the kept value before it, or to the first kept value if none comes before. The chain is then in order. So the fewest changes in a chain is its length minus the most values it can keep. Those kept values are its **longest non-decreasing subsequence**: values picked in order, never going down.

To find that number, ask a smaller question at each value. What is the most we can keep if this value is the last one kept? Call it `best`. Look at every earlier value in the chain that is not bigger, take the largest `best` among them, and add one. With no such value, `best` is 1.

The picture below fills `best`. Watch the green cells: they are the only ones the new value can build on.

<figure data-figure="every-earlier"></figure>

Each chain keeps its largest `best`, and the answer is `n` minus the total.

This is correct but slow. A chain holds about `n / k` values, and each looks at all the earlier ones. Over `k` chains that is O(n² / k) time. With 100,000 values and `k = 1`, it is about 5 billion looks. The space is O(n), for `best`.

## Keep the smallest end for each count

Say two values can be kept so far, finishing on 7 or on 5. Anything that can follow the 7 can also follow the 5. So the 7 is no longer needed.

For each number of kept values, then, store only the smallest value they can finish on. Call this list `ends`. It never goes down: keeping one more value can't let you finish lower.

A new value `x` can follow any end that is not bigger than it. So find the first end bigger than `x`:

- If there is one, `x` replaces it. The count is the same, and the finish is lower.
- If there is none, `x` extends the longest set, so append it.

Because `ends` is in order, a binary search finds the place.

The picture below does this for the third example. Watch the second chain: 5 replaces 7, and that lets the last 6 join.

<figure data-figure="ends"></figure>

After the first chain's 2 replaces 5, `ends` reads 2, 6. Those two can't be kept together, since 2 comes after 6. That is fine. Each end belongs to its own set, and only the number of ends counts.

### Why it is right

`ends` grows only when `x` can follow a real kept set of the longest size, so the count is never too high. It is never too low either. Take any set that could be kept. At each of its values, the end for that count is at most that value, and ends only get lower. So its next value always reaches the next count.

### The traps

**Equal values are allowed.** The search must find the first end *bigger* than `x`. Finding the first end at least as big makes an equal value replace its twin. On `[3, 3, 3]` with `k = 1`, that returns 2, but the answer is 0.

**Counting the drops is not enough.** The third example has two values smaller than the one two places before: the first 2, and the 5. But raising that 2 to 6 leaves the next 2 too small. The answer is 3.

### The cost

Each value does one binary search in a list of at most `n` ends. That is O(n log n) time. `ends` takes O(n) space.
