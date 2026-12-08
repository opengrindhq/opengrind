## Scan for the nearest town each step

Keep the best known time for every town. Start with the source at 0 and every other town at the limit, `1000000000`. Each step, look through the towns not yet finished and pick the one with the smallest time. Finish it, then check each road out of it: if reaching a neighbour through this town is faster, update that neighbour.

Once a town is finished its time can't drop, because no road takes negative time. So each town is finished once. The scan costs O(V) per step, so the run is O(V^2 + E) time and O(V + E) space. It is correct, but too slow for 10,000 towns.

## Heap of towns by distance

Replace the scan with a min-heap of `(time, town)` pairs. Pop the nearest entry. If its time is more than the best known time for that town, it is out of date, so skip it. Otherwise, relax each road out of the town: when the new time is smaller, record it and push the neighbour again. Pushing again leaves the old entry behind, which is why the skip step is needed.

On the first example, `vertex_count = 5`, roads `[0,1,4]`, `[0,2,1]`, `[2,1,2]`, `[1,3,5]`, `[3,4,3]`, source 0: town 0 is popped at 0, and it gives town 1 a time of 4 and town 2 a time of 1. Town 2 (time 1) is popped and improves town 1 to 3. Town 1 (time 3) gives town 3 a time of 8. Town 3 gives town 4 a time of 11. The answer is `[0, 3, 1, 8, 11]`.

Each road is looked at at most twice and each push or pop costs O(log V), so the run is O((V + E) log V) time and O(V + E) space.
