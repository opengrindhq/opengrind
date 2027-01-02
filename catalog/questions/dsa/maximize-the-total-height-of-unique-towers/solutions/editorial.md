## Walk down to a free height

Every tower wants its whole cap. When two towers have the same cap, only one of them can have it. Who should drop, and how far?

Start simply. Take the towers in the order given, and keep a set of the heights already taken. Each tower starts at its cap. While that height is taken, it goes down by one. It stops at the first free height.

The picture below runs this on `[9, 9, 2, 9]`. Watch the last tower: it has to walk past two taken heights.

<figure data-figure="walk-down"></figure>

If a tower walks below 1, every height it may use is taken, and the answer is `-1`.

### Why dropping is never a mistake

Could we lose less by moving another tower instead? Look at the unbroken run of taken heights the new tower walks into. A tower standing in that run can't move above it. The height just above the run is free, so a tower allowed to go there would have stopped there already.

So the towers in the run, plus the new one, are all stuck at or below the top of the run. They need one more height between them. The first free height below is the highest one left, and that is the one we take. This holds for any order of the towers.

### Cost

The walking is slow. If all `n` caps are equal, the last tower walks past `n - 1` heights. That adds up to O(n²) time: about 5 billion steps for 100,000 towers. The set of taken heights uses O(n) space.

## Sort and step down

Any order gives the best total, so we can choose the order that makes the walk unnecessary. Go from the highest cap to the lowest.

Now each new height is below all the ones before it. So every height below the last one given is free, and we can forget the set. The next tower's height is the smaller of two numbers: its own cap, and one less than the last height given.

The picture below runs this on the same towers. The last column shows the closed heights, from the last one given upwards. Each tower stands just under them, or at its own cap if that is lower.

<figure data-figure="step-down"></figure>

Sorting so that each choice is simple, then never changing a choice, is called a greedy method.

### Why nothing is missed

A tower jumps straight below the last height given. Could it jump over a free height it was allowed to use? No. A height is skipped only when a tower's cap is too low to reach it. Every later cap is at least as low, so no later tower can reach it either.

So each tower lands exactly where the walk would have stopped, and the total is the same.

### When there is no answer

If the next height would be below 1, the towers so far have used every height this tower may have. Return `-1`. The picture below shows it on `[3, 3, 3, 3]`.

<figure data-figure="no-room"></figure>

### Two traps

Lowering a tower by one only when its cap is taken isn't enough. The lower height may be taken too. The picture below shows that mistake on `[9, 9, 2, 9]`, where three caps are equal.

<figure data-figure="dropped-once"></figure>

Sorting the other way fails too. On `[1, 2, 3, 4, 5]`, starting from the lowest cap puts the first tower at 1. The next one would have to go below it, so that code returns `-1`. The answer is 15.

### Cost

Sorting takes O(n log n) time, and the pass after it takes O(n). The sorted copy uses O(n) space. The total can reach about 10¹⁴, so in C++ and Java it needs a 64-bit integer.
