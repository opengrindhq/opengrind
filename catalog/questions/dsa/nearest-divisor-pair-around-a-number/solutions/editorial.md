## Factor down from the root

Any number can be split into two factors, because 1 times the number always works. That pair has the widest gap, though. The closest pair is somewhere in between, and nothing says where.

The simplest way is to try every number `a` from 1 up: 1, 2, 3 and so on. When `a` divides the number, its partner is the number divided by `a`. Work out each gap and keep the smallest. With `num` near a billion, that can take a billion divisions for each of the two numbers. We need to know where the closest pair sits.

The picture below draws every pair for 24 as a bar, from the smaller number to the larger. Watch the bars get shorter.

<figure data-figure="nested-gaps"></figure>

As the smaller number grows, its partner shrinks, so the gap shrinks too. The two sides close in on the square root, where they would be equal. So the closest pair is the one whose smaller number is nearest to the root.

That tells us where to start and when to stop. Round the square root down and count down from there. The first number that divides gives the closest pair, and everything below it can be skipped.

Do this for `num + 1`, then for `num + 2`, and keep the pair with the smaller gap. The code calls each of the two numbers `target`. The picture below runs it for `num = 22`.

<figure data-figure="count-down"></figure>

The number 23 is prime, so its count goes all the way down to 1. The count always ends there at the latest, because 1 divides every number. For 24 the first try already works, and three rows are never tested.

The second pair doesn't always win. With `num = 20`, the pair for 21 is closer than the pair for 22.

<figure data-figure="first-stays"></figure>

### Why the first hit is the best

In every pair, the smaller number is at or below the square root. If both were above it, their product would be too large. So counting down from the root meets the smaller number of every pair, and the narrowest pair comes first.

Start at the root itself, not one below it. For `num = 99`, the number 100 is 10 × 10, with a gap of 0. Starting at 9 misses that pair and returns 5 and 20.

The other trap is to search only `num + 1`. For `num = 34`, the number 35 gives 5 and 7, a gap of 2. But 36 is 6 × 6, with no gap at all.

### Cost

Each count takes at most as many steps as the square root of its number, and there are two counts. So the time is O(√num). For a billion that is about 31,600 divisions for each number, even when it is prime. We store only a few numbers, so the space is O(1).
