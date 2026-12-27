## Try every first drop

The hard part is choosing the first floor. A high floor may break an egg and leave a long climb. A low floor may leave almost the whole building above.

Once one egg is broken, there is no choice left. The last egg must climb one floor at a time, from the lowest floor in doubt. If it skipped a floor and then broke, we would never know whether the skipped floor was safe.

So try every first floor `x` of a building with `k` floors. If the egg breaks, the last egg climbs the `x - 1` floors below. If it survives, `k - x` floors are left above, with both eggs still whole. That is the same question for a shorter building, so its answer is already known.

Luck can go either way, so each floor costs the worse of the two, plus this drop. Keep the cheapest floor. Fill in the answers from one floor up to `n`, which is dynamic programming.

Step through the picture, which has 6 floors. Watch the last step: blue rises, orange falls, and the best floor is where neither is large.

<figure data-figure="first-drop"></figure>

It is correct, because every first floor is tried and both outcomes are counted. A building of `k` floors tries `k` first drops. That adds up to O(n²) time, with O(n) space for the answers.

## Grow the drop step

The search above works out a best floor for every height. We can say directly where the first egg should go.

Start with a natural guess: move the first egg up in equal gaps. The picture below tries gaps of 3 on 10 floors.

<figure data-figure="equal-gaps"></figure>

An early break is cheap, and a late one costs 5. By the third drop, 3 drops are already spent, and the gap to climb is as tall as ever. So the gaps should shrink as drops are used up.

By how much? A drop made with `m` drops left leaves `m - 1` after it. If the egg breaks, those must climb every floor below it in the gap, so there can be at most `m - 1`. With the floor tested, the gap is `m` floors tall. The next gap has one drop fewer, so it is one floor shorter.

That is easiest to build backwards. The last drop settles 1 floor, the drop before it adds 2, then 3, and so on. Stop when the total reaches `n`.

Step through it on the same 10 floors. The purple floors are the plan.

<figure data-figure="grow-gaps"></figure>

Read the finished row from the ground up. The first egg drops from floors 4, 7, 9 and 10. A break on any of these leaves 3, 2, 1 or 0 floors to climb. Each time, the drops used plus the climb make 4.

### Why no plan does better

No gap can be taller, or a break would leave more floors than drops. So `m` drops settle at most `1 + 2 + ... + m` floors, which is `m(m + 1) / 2`. The answer is the first `m` where that reaches `n`.

It has to reach `n`, not stay under it. With 4 floors, 2 drops settle only 3, so the answer is 3. Rounding down returns 2. An exact fit is enough, though. With 3 floors, 2 drops settle all 3, and a loop that runs while `covered <= n` returns 3 instead of 2.

When the total goes past `n`, some gaps have floors to spare. Make them shorter, and the same number of drops still works.

### Cost

The total grows like `m² / 2`, so the loop runs about `√(2n)` times. That is O(√n) time: 45 passes for 1,000 floors. Two numbers are stored, so it is O(1) space.
