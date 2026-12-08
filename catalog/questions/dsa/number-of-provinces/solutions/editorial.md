## Spread the smallest label

Give each city its own label, its own number. Then go over every linked pair and give both cities the smaller of their two labels. Repeat the sweep until no label changes. Cities in one province end up sharing the smallest label in that province, and no two provinces share a label, so the number of distinct labels is the answer. A label can travel only one link per sweep, so this can take up to `n` sweeps of `n²` checks: O(n³) time, O(n) space.

## Walk from each unmarked city

Go through the cities in order. When a city is not yet marked, it starts a new province, so add one to the count. Walk outward from it, through every link, and mark each city you reach. The walk never leaves the province, since the province has no links outside itself. Later cities that are already marked belong to a province counted earlier. Each matrix entry is read once: O(n²) time, O(n) space.

Take the first example, `is_connected = [[1,1,0,0],[1,1,0,0],[0,0,1,0],[0,0,0,1]]`. City 0 is unmarked, so it starts province 1, and its walk marks city 1 through the link 0-1. City 2 is unmarked, so it starts province 2. City 3 starts province 3. The answer is 3.
