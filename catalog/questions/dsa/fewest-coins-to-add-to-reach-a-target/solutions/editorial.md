## Keep every amount we can make

A new coin can be worth anything, so there are far too many sets of coins to try. We need to know which coins are worth adding.

Start with what the given coins make. Put them in one at a time, and keep a set of every amount up to `target`. A new coin keeps all the old amounts. It also makes its own worth, and its worth on top of each old amount.

When the given coins are used up, look for the first amount missing from the set. Nothing we have can make it, so we must add a coin. Add one worth exactly that amount, update the set, and look again. The next part shows why that is the right coin.

The picture below does this for `coins = [4, 1]` and `target = 10`. Watch the marker at the first amount missing.

<figure data-figure="every-sum"></figure>

This is correct, but slow. Each coin may walk over every amount in the set. With 100,000 coins and a target of 100,000, that is up to 10 billion steps. Each added coin at least doubles the stretch we can make from 1 up, so about log `target` coins are added. With `n` given coins, the time is O(target · (n + log target)). The set takes O(target) space.

## Keep only how far the coins reach

Look at the amounts below the first missing one. All of them can be made. So one number describes them: the **reach**, the biggest amount where everything from 1 up to it can be made. The first missing amount is always `reach + 1`.

What does one more coin do to the reach? The picture below starts with a reach of 3, so 4 is missing. It tries a coin below 4, then 4 itself, then one above it.

<figure data-figure="one-more"></figure>

A coin no bigger than `reach + 1` grows the reach by its worth. A bigger coin leaves `reach + 1` missing.

That decides every step. Sort the coins, and look at the smallest one not used yet. If it is at most `reach + 1`, use it, for free. If it is bigger, or no coin is left, add a coin worth `reach + 1`. Stop when the reach is at least `target`.

The picture below runs this on the same coins. Watch each coin colour a whole stretch of amounts at once.

<figure data-figure="reach"></figure>

### Why it adds the fewest

We add a coin only when we have to. Every unused coin is bigger than `reach + 1`, so none of them can help make it.

The added coin must be at most `reach + 1`, or that amount stays missing. Of those, `reach + 1` itself takes us furthest. Reaching further never hurts: any coin that was small enough before still is. Always taking the choice that gets furthest is called a greedy method.

### Traps

**Refusing a coin equal to `reach + 1`.** That coin makes exactly the missing amount. With `<= reach` as the test, `coins = [1, 2]` and `target = 3` returns 1, but nothing needs adding.

**Skipping the sort.** With `coins = [12, 8, 3]` and `target = 12`, the 12 is looked at first and hides the 3 behind it. The answer comes out as 4, not 3.

**Running out of coins.** With `coins = [4, 1]` and `target = 10`, both coins are used and 8 is still missing. Check that a coin is left before reading it.

### Cost

Sorting takes O(n log n) time. After that, each step uses a given coin or adds one. Each added coin more than doubles the reach, so 17 are enough for any target up to 100,000. In total that is O(n log n + log target) time. The sorted copy of the coins takes O(n) space.
