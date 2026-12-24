## Sort by efficiency and re-sort candidate speeds

A team's performance is its total speed times its lowest efficiency, and the two pull against each other. A fast worker adds speed, but may drag the lowest efficiency down for the whole team.

So taking the `k` fastest workers fails. In the fourth example they have speeds 8, 7 and 6, but the fastest has efficiency 2. That team reaches only 21 × 2 = 42, and the answer is 96.

Fix one of the two first. Pick a worker, and accept only workers at least as efficient. Nothing pulls against speed any more, so the best team is the `k` fastest workers allowed.

Now let each worker set that lowest efficiency in turn. If we line them up by efficiency, highest first, the workers allowed are the ones passed so far.

The picture below does this on the fourth example. Each step sorts all the allowed speeds again, and the grid shows every sort.

<figure data-figure="sort-each-time"></figure>

This is correct. The best team has some least efficient member, and that member gets a turn.

But look at the grid: each row is the row above with one speed added. For 100,000 workers that is 100,000 sorts, most of them long. It takes O(n² log n) time and O(n) space.

## Sort by efficiency and maintain a min-heap of speeds

Think of a performance as the area of a box. The box is as wide as the team's total speed, and as high as its lowest efficiency.

Going down the line, the height only falls, so everyone we have passed stays allowed. For each height we want the widest box, which needs only the `k` fastest speeds so far.

When a new speed makes one too many, the slowest leaves. It is never needed again, because `k` others at least as fast stay allowed at every lower height.

To find the slowest quickly, use a min-heap, a structure that keeps its smallest item in front. Keep the total speed beside it, and subtract each speed that leaves.

The picture below runs this on the same example. Watch the box get lower at every step, and wider when a fast worker joins.

<figure data-figure="box"></figure>

### Why nothing is missed

Each worker still sets the height once. The heap holds the same `k` speeds the sort would put first, so each box is the same as before. When efficiencies tie, the last of the tied workers sees them all.

Sometimes the new worker leaves at once, as speed 1 does in the picture. The box is then lower than the team held could reach. Its area is too small, never too big, and that same team was already measured at its own height.

A team may have fewer than `k` workers, so measure the box at every step. Suppose we waited until `k` were held. With `speed = [2, 9, 1, 3]`, `efficiency = [3, 12, 2, 4]` and `k = 4`, we would return 15 × 2 = 30. The worker with speed 9 alone reaches 9 × 12 = 108.

### The modulo comes last

A larger number can leave a smaller remainder. With `k = 1`, one worker reaches 1,000,800,000 and another 1,000,000,000. After the modulo, the first becomes 799,993 and looks smaller. So compare the full values, and reduce only the winner.

Those values can reach 10¹⁸. That fits a 64-bit integer in C++ and Java. JavaScript needs BigInt, since its plain numbers are exact only up to about 9 × 10¹⁵.

### Cost

Sorting the workers takes O(n log n) time. Each speed joins the heap once and leaves at most once, for O(log k) each time. So the whole takes O(n log n) time. The sorted workers and the heap take O(n) space.
