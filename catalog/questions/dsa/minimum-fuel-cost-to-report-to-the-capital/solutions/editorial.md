## Follow every person to the capital

People can share cars, change cars and wait, so there are many ways to plan the trip. It is hard to see which one burns the least.

So don't plan trips. Look at one road at a time. There is only one route from each city to the capital, so we know exactly who must cross each road.

The simplest way to count them is to follow each person. The picture below does this on the fourth example. Watch the number on the road from city 4.

<figure data-figure="every-trip"></figure>

Now turn people into cars. Three people with two seats per car need two cars, even though one seat stays free. In general a road needs `people / seats` cars, rounded up, and each one burns a litre there. The next picture does this for every road.

<figure data-figure="cars-for-count"></figure>

This is correct, but slow. A trip can be as long as the tree is deep, so the time is O(n × depth). On a straight line of 100,000 cities, the trips add up to about 5 billion roads. The parents, the counts and the neighbour lists take O(n) space.

## Count the cities below each road, then add the cars

City 4's road was driven three times just to learn that three people cross it. But everyone from cities 2 and 3 has to pass through city 4. If we know how many come from each of them, city 4's count is one small sum: 1 + 1 + its own person = 3.

So each road's count is the number of cities below it, and each count comes from the counts just below. That works only if those are finished first.

To get such an order, start at the capital and list the cities outward, nearest first (**breadth-first search**). Every city is listed after its parent, the next city on the way to the capital. Read the list backwards, and every city comes after all the cities below it.

In the picture below, each number is the people gathered in a city so far. Watch city 4: its count is complete when its turn comes. At that moment its road's cars can be added too.

<figure data-figure="count-below"></figure>

A city with everything below it is a **subtree**. Working out subtree counts from the far ends toward the root is called bottom-up tree DP.

### Why it's correct

Everyone below a road must cross it, and a car holds only `seats` of them. So no plan can use fewer cars there than the count divided by the seats, rounded up.

That many is also enough on every road at once. Let people wait in each city until everyone from below has arrived, then fill the cars. There are always enough cars: each city adds one person and also one car. Every road reaches its own minimum, so the total is the minimum too.

### Three near misses

- **Rounding down** loses the car that isn't full. On `floor-trap`, four roads carry one person each and a car seats three. Rounding down gives 0 litres, but the answer is 4.
- **One car for each person** ignores sharing. On `one-car-per-rep-trap` it gives 3, but the answer is 2.
- **Going from the highest city number down,** and not backwards through the list, can use a count too early. On `example-4`, city 4 comes before cities 2 and 3, so its road gets one car. That gives 5, but the answer is 6.

The answer can also pass the 32-bit limit. A line of 100,000 cities with one seat per car needs 4,999,950,000 litres, so Java and C++ keep `fuel` in a 64-bit integer.

### Cost

Listing the cities looks at each road twice, and the pass back looks at each city once. The time is O(n). The neighbour lists, parents, order and counts take O(n) space.
