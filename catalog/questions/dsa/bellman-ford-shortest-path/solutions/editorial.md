## Repeat passes over every route

Set the source to cost 0 and every other city to the limit, `1000000000`. A pass goes through every route in turn. For a route from city `a` to city `b` with cost `c`, if `a` has a known cost and `cost[a] + c` is less than `cost[b]`, lower `cost[b]`. A city that is still at the limit is unknown, so its routes are skipped.

A cheapest path that never repeats a city uses at most V - 1 routes. After V - 1 passes every cost that can be settled is settled. One more pass that still changes something means a loop is making costs fall forever, so the answer is `[-1]`.

To catch a negative loop anywhere in the network, including one the source can't reach, run the same passes with every city starting at 0. This acts as if each city had a free route in from outside. If costs still fall after V passes, a negative loop exists.

On the first example, `vertex_count = 4`, routes `[0,1,4]`, `[0,2,5]`, `[1,2,-3]`, `[2,3,2]`, source 0: the first pass gives city 1 cost 4, city 2 cost 5 and then 1 (through city 1), and city 3 cost 3. The second pass changes nothing, so the answer is `[0, 4, 1, 3]`.

This takes O(V * E) time, since each pass costs O(E) and there are up to V passes. The space is O(V).
