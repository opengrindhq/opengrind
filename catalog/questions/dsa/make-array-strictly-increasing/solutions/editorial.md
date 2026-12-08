## Try every value that fits

Walk through `arr1` once, and track the fewest changes that end at each possible last value. For each value, the options are to keep it, if it is above the last value, or to change it to any value in `arr2` above the last value. Every option is legal, so the answer is correct. But with 2000 values in each array, there can be about 2000 states, each trying about 2000 replacements, for every one of the 2000 positions. That is roughly 8 billion steps. Time O(n × m²). Space O(n + m).

## Track the cheapest last value

The same walk, with one change. When a value has to be replaced, only the smallest value in `arr2` above the last one is worth trying. A smaller last value leaves more room for what comes next, and it costs the same single change. So each state has at most two moves: keep the value, or replace it with that smallest value.

Sort `arr2` and remove repeats. Find the smallest value above `last` by binary search. Keep a map from last value to the fewest changes, and at the end, the answer is the smallest count in the map.

On the first example, `arr1 = [1, 5, 3]` and `arr2 = [2, 4]`. The states, as last value: fewest changes, are:

- After `1`: {1: 0, 2: 1}. Keep 1, or replace it with 2.
- After `5`: {5: 0, 2: 1, 4: 2}. Keep 5, or replace it with 2 or 4.
- After `3`: {3: 1, 4: 2}. Keeping 3 after the state 2 costs one change. The 4 comes from the state 2 with one more change, so two in all.

The fewest changes is 1: replace 5 with 2.

Time O(n × m × log m). Space O(m).
