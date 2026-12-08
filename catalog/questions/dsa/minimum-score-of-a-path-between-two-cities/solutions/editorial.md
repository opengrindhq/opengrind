## Walk everything reachable from city 1

A route can go back over a road it already used, and it can pass through any city again. So once a route reaches a road, it can use that road. That means the score can be as low as the shortest road the walk from city 1 can touch, and no lower.

So start at city 1 and visit every city you can reach, the way a breadth-first walk does. Each time you look at a road from a city you have reached, check whether its length beats the shortest seen so far. When the walk ends, the shortest road seen is the answer. City n is always among the reached cities, because the input guarantees a route.

Roads that the walk never touches are cut off from city 1, so they are ignored. That is why you keep looking at roads from every reached city, not only the ones that lead toward city n.

Walk through the first example, with `n = 5` and roads `[1,2,4]`, `[2,5,8]`, `[1,3,7]`, `[3,4,3]`, `[4,5,6]`. Start at city 1 and look at its roads: 4 and 7, so the shortest is 4. The walk then reaches cities 2 and 3. City 2 adds road 8, and city 3 adds road 3 to city 4, so the shortest becomes 3. Every city is reached, and the shortest road seen is 3.

Complexity: O(n + m) time for n cities and m roads, since each road is looked at a constant number of times. O(n + m) space for the adjacency lists and the seen marks.
