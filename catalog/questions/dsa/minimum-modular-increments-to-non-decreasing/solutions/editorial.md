## Search the limit, then check greedily

Raising a small value can put it above the next one. And a value that is too large can still come down, by going past the top to 0. So each choice changes what the later values need.

First, look at what an operation costs. It bumps every value you pick, all at once. The picture below puts the fourth example in order.

<figure data-figure="shared-bumps"></figure>

A value that needs 2 bumps joins two operations. A value that needs 1 joins one of the same two. So the number of operations is the most bumps any one value takes.

That lets us ask a smaller question. Name a limit: if no value may take more than this many bumps, can the list be put in order? The answer is the smallest limit that works.

### Check one limit

Take the values from the left. Call the lowest number the next value may land on the floor. It starts at 0.

A value should land as low as it can without going below the floor. There are three cases:

- **It can reach the floor within the limit.** It lands there, even if it has to go past the top.
- **It can't, but it is already above the floor.** It stays where it is, and the floor rises to it.
- **It can't, and it is below the floor.** It has nowhere to land, so the limit is too small.

The bumps needed to reach the floor are `(floor - value) % modulus`. The remainder counts the trip past the top.

The picture below checks three limits. Watch the two bands: the value lands on the lowest number they share.

<figure data-figure="scan-limit"></figure>

Landing low is always safe. The next value must land at or above this one, so a lower landing leaves it every choice a higher one would, and more. Always taking the choice that is safe right now is called a greedy scan.

### Search the limits

We could check limit 0, then 1, then 2, until one works. With a modulus of 100,000 and 100,000 values, that can take 10 billion steps.

But one check tells us about many limits. If a limit works, the same landings are allowed under every larger one. If it is too small, every smaller one is too.

So keep `low` and `high`, with the answer between them, and check the middle limit, `mid`. If it works, move `high` onto it. If not, move `low` to `mid + 1`. Watch the crosses below.

<figure data-figure="halve-limits"></figure>

Halving a range of possible answers like this is called binary search on the answer. A limit is crossed out only when it is too small, or when a smaller one works. The answer is neither, so it is never lost.

### Three traps

- **Forgetting that a value can come down.** On `wrap-needed`, one bump turns 4 into 0. Code that leaves every value above the floor alone returns 3, but the answer is 1.
- **Adding up the bumps.** On `example-4`, the values take 3 bumps in all. Two of them share an operation, so the answer is 2.
- **A negative remainder.** In C++, Java and JavaScript, `(0 - 4) % 5` is -4, which passes every limit. On `wrap-needed` that returns 0. Add `modulus` before taking the remainder.

### Cost

One check walks the list once, which is O(N). The range of limits starts at the modulus, M, and halves each time, so 100,000 limits need about 17 checks. That is O(N log M) time. We store only a few numbers, so it is O(1) space.
