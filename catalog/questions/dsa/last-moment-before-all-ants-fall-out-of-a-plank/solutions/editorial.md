## Play out every meeting

One ant on its own is easy: it walks to an end and falls. With many ants, every meeting sends two of them back, and each may meet others before it falls.

The direct way is to play it out, second by second. Move every ant, turn the ones that meet, and drop the ones that reach an end. The answer is the second when the plank becomes empty.

Two details matter. Ants never get past each other, so their left-to-right order never changes, and only neighbours can meet. And two ants one apart meet halfway between two positions, so each second is played as two half steps.

There can be `n` seconds, and each one touches every ant still on the plank. That is O(n × ants) time and O(ants) space. With 10,001 ants all walking left on a plank of 10,000, it is about 100 million half steps.

### What a meeting changes

The picture below runs this on the fourth example. Every ant gets a dot each second. Above, the dots are joined by ant. Below, the same dots are joined by direction, blue for right and orange for left.

Watch seconds 1 and 2, when ants meet. The lines above bend. The lines below cross and run straight on.

<figure data-figure="meetings"></figure>

Just after a meeting, one ant leaves that spot going left and one leaves it going right. We would see the same if they had walked through each other. Only which ant is which has changed, and the question never asks that.

## Walk every ant, second by second

So drop the turns, and let every ant walk straight on. The same spots are taken at every moment, so the falls happen at the same seconds.

The code gets shorter: no order, no neighbours, no half steps. Each second, move every ant one step, and drop it when it reaches the end it faces.

But each second still touches every ant on the plank. The cost stays at O(n × ants) time and O(ants) space.

## Largest distance to the edge each ant walks towards

A walk that never turns needs no simulation. At one unit per second, it takes as many seconds as the distance to the end it faces:

- A walk to the left from `x` ends at second `x`.
- A walk to the right from `x` ends at second `n - x`.

The answer is the largest of these. The picture below takes the same three ants, one at a time.

<figure data-figure="walks"></figure>

### Why it's correct

A meeting never changes which spots are taken, or how many ants leave each spot in each direction. So the ants fall at the same seconds, whether they turn or not.

One ant's own fall can change. Ant C starts at 5 walking left, yet it falls off the right end at second 6. It finishes the walk that ant A began at 1. The list of falls is still 3, 5 and 6.

### Two easy mistakes

**Measuring to the nearer end.** The direction picks the end, not the distance. With `n = 10` and right walkers at 1 and 2, the ant at 1 has 9 steps to go. The nearer ends give 2 instead of 9.

**Measuring every ant from the left end.** With `n = 10`, a left walker at 2 and a right walker at 9, the ant at 9 has only 1 step to go. The answer is 2, not 9.

### Cost

Each ant is read once, and there are at most `n + 1` ants, so this is O(n) time. Only the latest fall so far is kept, so it is O(1) space.
