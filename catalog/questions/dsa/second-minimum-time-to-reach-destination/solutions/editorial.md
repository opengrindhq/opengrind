## Track every reachable intersection, road by road

Keep the set of intersections you could be standing at after exactly `k` roads, for `k = 0, 1, 2`, and so on. Each time the last intersection is in the set, `k` is a road count that works. Stop once you have two. Then turn the second count into minutes by stepping through the lights.

This is correct, but each step touches the whole set. On a long row of intersections the second count is about `n`, so the work is O(L (n + m)) with `L` the second count: around ten thousand steps over ten thousand intersections. Space is O(n).

## Two fewest-road counts, then simulate the lights

The lights depend only on how many roads you have crossed, not which ones. So the question becomes: what is the second smallest road count that reaches the last intersection?

A breadth-first search from intersection 1 finds it. Each intersection gets a first count, the fewest roads to reach it, and a second count, the next larger one that also reaches it. A second arrival with the same count as the first adds nothing, so it is skipped. Once you have the second count, simulate that many departures, waiting at each red light. Time is O(n + m) and space is O(n + m).

On the first example (roads 1-2, 2-3, 3-4, road time 2, lights change every 3 minutes), the fewest roads to 4 is 3 and the next count is 5. Simulating five departures: leave at 0 and arrive at 2; leave at 2 and arrive at 4; the light at 3 is red, so wait until 6 and arrive at 8; leave at 8 and arrive at 10; the light at 3 is red, so wait until 12 and arrive at 14. The answer is 14.
