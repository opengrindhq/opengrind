## Walk every representative home

For each city, follow its representative up the roads to the capital. Every road walked gets one more person on it. When all walks are done, each road has a count: the number of cities below it, itself included. A road carrying that many people needs enough cars to seat them, so it costs the count divided by the seats, rounded up. Add that over all roads.

This is correct. But a walk can be as long as the tree is deep, and on a long straight line of 100,000 cities the walks add up to billions of steps. It is O(n * depth) time.

## Count the cities below each road

The walks are not needed. The count on a road only depends on the subtree below it, so compute the counts from the bottom up. Root the tree at the capital and list the cities so that every parent comes before its children. Going through that list backwards, each city's count is complete before it is added to its parent's count, and its road's fuel can be added at the same moment.

Why rounding up is right: every person below a road has to cross it, and one car holds at most `seats` of them, so at least `ceil(count / seats)` cars must cross. The same number is enough, because the people can gather in the city below the road and leave in full cars.

Walk through the second example: roads `[[1,0],[2,0],[3,2],[4,2]]` with `seats = 3`.

| Road (city to parent) | Cities below, itself included | Cars | Fuel |
|---|---|---|---|
| 1 to 0 | 1 | ceil(1 / 3) = 1 | 1 |
| 2 to 0 | 3 (cities 2, 3, 4) | ceil(3 / 3) = 1 | 1 |
| 3 to 2 | 1 | 1 | 1 |
| 4 to 2 | 1 | 1 | 1 |

The total is 4. Each city is visited a constant number of times, so this is O(n) time and O(n) space.
