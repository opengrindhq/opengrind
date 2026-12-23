## Count the car at every kilometre

Each trip may fit in the car on its own. The trouble comes when trips overlap, because then their people need seats at the same time.

So look at one kilometre and ask: who is in the car here? A trip is on board from its pickup up to its drop-off, but not at the drop-off itself. Add up the passengers of those trips and compare the total with the seats. Do that for every kilometre of the road.

The picture below runs this on the fourth example, `trips = [[2, 1, 5], [5, 4, 7], [4, 0, 3], [3, 3, 6]]` with 6 seats. Each step fills one column of the grid. Watch kilometre 2: nothing changed there since kilometre 1, but every trip is asked again.

<figure data-figure="count-each"></figure>

No kilometre is skipped, so it is correct. But it asks every trip again at every kilometre. That is O(L × n) time, where `L` is the length of the road and `n` the number of trips. It takes O(1) space. At the limits that is about a million checks, which still runs in time. On a longer road with more trips, it would not.

## Record the changes and run a total

At kilometre 2 in that run, nobody got on or off, so counting again told us nothing. The number of people changes only where a trip starts or ends. If we know every change, we can add them up as we drive and never ask a trip twice.

So keep an array `change` with one box for each kilometre, up to the farthest drop-off. For each trip, add its passengers at the pickup and take them away at the drop-off. The picture below does this for the same four trips. Watch kilometre 3 on the last step, where one group gets off and another gets on.

<figure data-figure="record"></figure>

That box holds −4 + 3 = −1: one person fewer than before.

Now drive along the road with a running total that starts at 0. At each kilometre, add its box to the total, then compare with the 6 seats.

<figure data-figure="total"></figure>

At kilometre 4 there are 10 people for 6 seats, so the answer is `false` and the drive stops. These are the same totals as in the last row of the grid above, but no trip was asked twice.

An array of changes like this is called a difference array. The running total over it is a prefix sum: the sum of every box up to this one.

### Why the total is right

Take one trip and one kilometre. Before the pickup, the trip has added nothing to the total. From the pickup on, it has added its passengers. From the drop-off on, it has added them and taken them away, which makes 0. So the total counts exactly the trips that are on board.

The order at a shared stop is safe too. A box holds the people getting on less the people getting off, and we compare with the seats only after adding the whole box.

### When one group leaves as another gets on

The common mistake is to count people at the kilometre where they get off. The picture below does that on `trips = [[3, 0, 2], [3, 2, 4]]` with 3 seats. Watch kilometre 2.

<figure data-figure="shared-stop"></figure>

It returns `false`, but the first group has left before the second gets on, so the answer is `true`. In the difference array, that is why the passengers are taken away at `end` itself, and not one kilometre later.

### Cost

Finding the farthest drop-off looks at each trip once. Then each trip writes two boxes, and the drive reads each box once. That is O(n + L) time, where `L` is now the farthest drop-off. The array has a box for each kilometre up to there, so it takes O(L) space.
