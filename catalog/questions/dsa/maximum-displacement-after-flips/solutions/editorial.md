## Try every choice of flips

We must flip exactly `flips` commands, but we don't know which ones. We don't even know which side of 0 to aim for.

The simplest way is to try them all. At each command there are two choices: flip it or keep it. Keep count of the flips still owed, so that every walk uses exactly the right number.

The picture below does this for the fourth example, `SRRR` with 3 flips. Each line down is one command. Watch where the finished walks end.

<figure data-figure="every-choice"></figure>

No choice is skipped, so the answer is right. But every extra command can double the number of walks. That is O(2ⁿ) time, hopeless for 100,000 commands. The recursion goes one call deep per command, so it takes O(n) space.

The picture also shows the waste. Three of the four walks end on 0. They keep a different R each, but they all hold two S and two R. The order of the steps never changes where a walk ends. Only the number of S and R does.

## Count the steps, then flip toward each side

So count the letters. The walk starts out ending at the number of S minus the number of R.

Turning an R into an S swaps one step back for one step forward. That raises the end point by 2. Turning an S into an R lowers it by 2. So each flip has only two possible effects.

The farthest end point is either the highest we can reach or the lowest. Work out both:

- **Going up,** flip an R while any are left.
- **Going down,** flip an S while any are left.

The count must be exact. If the helpful letters run out, the flips still owed hit the other letter and cost 2 each.

The picture below makes the same 3 flips on `SRRR`, pulling up in blue and down in pink. Watch the pink side once its only S is used.

<figure data-figure="two-ends"></figure>

Pulling up reaches 4. Pulling down touches −4 after one flip, but two more flips are owed, so it finishes on 0. The answer is 4.

Taking the best move at each step like this is called a greedy method.

### Why it is correct

Every allowed choice turns some number of R into S, and spends the rest of its flips on S. One more R flipped means one fewer S flipped, which moves the end point up by 4. So the most R flips gives the highest end point, and the fewest gives the lowest. Everything else ends between the two, and no point between two ends is farther from 0 than both of them.

### The side that is easy to forget

It is tempting to only pull up. Take `SSSSSSRR` with 5 flips, one of the hidden tests. The walk already leans forward, so up looks like the right way. The picture below shows what happens.

<figure data-figure="up-only"></figure>

Only two R can be flipped. The other three flips drag the end point back down to 2. Flipping five S instead ends on −6, a distance of 6.

### Cost

Counting reads each command once. The loop then runs once per flip, and there are at most `n` flips. So this is O(n) time. Only a few numbers are stored, so it is O(1) space.

The loop can also be replaced by arithmetic. Going up, `min(flips, back)` flips help and the rest hurt, where `back` is the number of R. The count of the letters still takes O(n).
