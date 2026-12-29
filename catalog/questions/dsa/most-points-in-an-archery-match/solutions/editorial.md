## Try every set of targets Bob can win

Bob can't win every target, and it isn't clear which ones to give up. Taking a target spends arrows that another one may need.

Start with a single target. If Alice has 3 arrows there, how many should Bob shoot? The picture below tries a few counts, then prices all twelve targets.

<figure data-figure="price"></figure>

So each target has a fixed price, `alice_arrows[k] + 1`, and a fixed reward, `k` points. Any other count wastes arrows. The question becomes: which targets should Bob pay for?

### Why not take the highest targets first?

It sounds right to start at target 11 and pay for everything Bob can still afford. The picture below runs that rule on the fourth example, where Bob has 9 arrows. Watch what target 10 costs him.

<figure data-figure="highest-first"></figure>

The rule stops at 45 points. Target 10 is worth a lot, but it uses up the arrows for three cheaper targets that score more together. A rule that looks at one target at a time can't see that. We have to compare whole sets of targets.

### Count through the sets

Each target is either in the set or out of it. That makes 2 × 2 × … × 2 = 2¹² = 4,096 sets, few enough to try them all.

We also need a way to list them. The picture below gives each set a number, using one binary digit for each target.

<figure data-figure="set-numbers"></figure>

A number used this way is called a bitmask. In the code, `mask` counts from 0 to 4,095. The test `(mask >> target) & 1` reads one digit, and is 1 when that target is in the set.

Set 2,016, for example, is 011111100000 in binary. From the right, counting from 0, digits 5 to 10 are ones. So it is the set of targets 5 to 10.

For each set, add up its prices and its points. If the arrows fit, and the points beat the best so far, keep that set. The picture below shows six of the 4,096 sets for the same example.

<figure data-figure="every-set"></figure>

The best set scores 50. It leaves out target 10 and wins targets 4, 5 and 6 instead.

### Give back all the arrows

The answer is a list of counts, not a score, and it must use every arrow. The last picture turns the best set into that list.

<figure data-figure="hand-out"></figure>

Forgetting the spare arrow is an easy slip. The score is still right, but the counts add up to 8 instead of 9, so the answer is rejected.

### Why it is correct

Whatever Bob shoots, he wins some set of targets. Winning it took at least the sum of its prices. So that sum fits in his arrows, and the loop has counted that set's points. No way of shooting can beat the best set we keep.

There is always an answer to return, because the empty set costs nothing. When two sets tie, either one is accepted.

### Cost

There are 2¹² sets, and each one looks at 12 targets. That is about 49,000 checks, however many arrows there are. In general, `m` targets take O(2^m × m) time. With `m` fixed at 12, it is a constant.

The loop keeps only a few numbers, and the answer always has 12 entries. So the space is O(1).
