## Try every assignment of values

One city's value can count in many roads at once. So a choice made for one road changes others, and it isn't clear where to start.

The simplest way is to try everything. Hand out the values 1 to `n` in every possible order. For each assignment, add the two values at the ends of every road, and keep the largest total.

The picture below does this for the second example. Watch city 2: both roads end there, so its value goes into every total twice.

<figure data-figure="every-order"></figure>

It is correct, because the best assignment is one of those tried. But `n` cities have n! assignments, and 12 cities already give about 479 million. With m roads, that is O(n! × m) time and O(n) space.

## Count roads, then give the largest values to the busiest cities

City 2 gives the hint. Don't ask what each road is worth. Ask how many times each city's value is added.

The answer is its number of roads, also called its degree. It is the same whatever values we hand out. The picture below counts it on the fourth example, one road at a time.

<figure data-figure="count-roads"></figure>

So the total is each city's value times its road count, added up. The counts are fixed. We only choose which value meets which count.

Take two cities, where the one with fewer roads holds the bigger value. The picture below lets them trade.

<figure data-figure="trade"></figure>

The city with more roads gains more often than the other loses. So bigger values belong with bigger counts. Sort the cities by road count, then hand out 1, 2, 3 and so on in that order.

Watch the rows named roads and value below. The road counts never go down from left to right, and neither do the values.

<figure data-figure="hand-out"></figure>

### Why it's correct

Start from any assignment. If a city with fewer roads holds a bigger value than a city with more, let the two trade. The total goes up. Keep going until no such pair is left, and the values follow the road counts.

Cities with equal counts can trade freely, since the gain and the loss cancel. Cities 2 and 3 tie in the picture, and either order gives 31. So the sort may break ties any way it likes. This pairing rule is called the rearrangement inequality.

### Mistakes to avoid

Handing out the values the wrong way round, with 1 for the city with the most roads, fails on `star-hub`. It returns 18, and the answer is 30.

Giving out large values as cities appear in the road list fails on `increasing-path`. There, the end city 0 takes the 5 but has only one road. The result is 24, and the answer is 27.

The total can pass the 32-bit limit. On `star-large` it is 3,749,925,000, so C++ and Java need a 64-bit total.

### Cost

Counting reads each of the m roads once. Sorting n cities takes O(n log n), and the last pass takes O(n). The time is O(n log n + m). The space is O(n), for the counts and the order.
