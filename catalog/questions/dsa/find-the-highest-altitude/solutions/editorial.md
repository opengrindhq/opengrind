## Keep a running total

The input holds only changes, never an altitude. We want the highest altitude, so we have to work the altitudes out first.

One way is to add up the gains from the start, again for every point. Point 3 needs three gains, point 4 needs the same three and one more. For `n` gains that is about n²/2 additions, which is O(n²) time. Almost all of them repeat a sum we just did.

The altitude at a point is the altitude at the point before it, plus one gain. So we carry the altitude along and add each gain once. A sum carried along like this is called a running total. Its values, one for each point, are the prefix sums of `gain`.

We also carry `highest`, the best altitude so far. The start is a point on the trail, so both numbers begin at 0.

The picture below walks the first example, `gain = [2, -1, 3, -4]`. Watch the green line: it moves up when the hiker passes it, and never comes down.

<figure data-figure="walk"></figure>

The walk ends back at altitude 0, but the answer is 4. That is why we compare at every point, not only at the end.

### Why it's correct

The altitude starts at 0, which is right for point 0. Each gain then moves it exactly as it moves the hiker, so it is right at every later point too. `highest` starts with point 0 and is compared with every other point, so no point is missed.

### Ways to get it wrong

**Leaving out the start.** It is tempting to let `highest` begin empty and take the first altitude it sees. The picture below runs that on the second example, where the trail drops at once and never climbs back.

<figure data-figure="start-left-out"></figure>

It returns -3, but the answer is 0. Starting `highest` at `gain[0]` fails in the same way.

**Returning the last altitude.** On `gain = [5, -1, -1]` the walk ends at 3, but it passed 5 on the way.

**Returning the largest gain.** Gains add up. On `gain = [2, 2, 2]` no single gain is more than 2, but the hiker reaches 6.

### Cost

Each gain is read once and takes one addition and one comparison, so this is O(n) time. Only the altitude and the highest are stored, so it is O(1) space.
