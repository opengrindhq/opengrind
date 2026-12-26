## Swap neighbours inside each group

One list holds two groups, and they are woven together. The even positions must go up from left to right while the odd positions go down. No single sort of the whole list can do both.

The rules keep the groups apart, though. A value at an even position never moves to an odd one, and the other way round. So we can work on one group at a time, as if the other weren't there.

The plain way is **bubble sort**. Copy one group into a row of its own. Compare each pair of neighbours, and swap the two if they are out of order. After one pass the group's last value is in place. Repeat on the values before it until all are in order, then write the group back.

In the picture below, watch the blue group settle from its right end.

<figure data-figure="swap-neighbours"></figure>

Each group has about `n / 2` values, and every pass goes over most of them again. That makes O(n²) comparisons. With at most 100 values it is quick, but a list ten times longer needs about a hundred times the work.

## Sort each group once

Bubble sort only ever compares neighbours, so a value may need many swaps to cross its group. The sort built into every language does the same job in far fewer comparisons.

So there are three stages: collect the two groups, sort each one, and place the values back.

Collecting takes one walk through the list. Only the position decides which row a value joins.

<figure data-figure="collect"></figure>

Next, sort `evens` from smallest to largest and `odds` from largest to smallest. Then fill the result from left to right.

Which value does position `i` take? The even positions 0, 2, 4 take the values at places 0, 1, 2 of `evens`. The odd positions 1, 3, 5 do the same with `odds`. In both cases that is `k = i / 2`, rounded down.

<figure data-figure="place"></figure>

Java sorts a plain `int` array only from smallest to largest. So its code reads `odds` from the far end, which gives the same values.

### Why it's correct

A value is collected from an even position and placed on an even position, so it never leaves its group. The same holds for the odd ones. Within a group, positions from left to right take values in sorted order. That is exactly what the two rules ask for.

A tempting shortcut is to sort all the values together. It gives the smaller half to the even positions and the larger half to the odd ones. The picture below tries it on `global-deal-trap`. Each colour shows where a value started, so watch for a colour on the wrong position.

<figure data-figure="deal-halves"></figure>

The other slip is sorting both groups the same way. On `[5, 9, 2, 2]`, the test `odd-direction-trap`, the odd positions must read 9, 2. Sorting them upward gives 2, 9.

### Cost

Collecting and placing each visit every position once. Sorting is the larger part, so the total time is O(n log n). The two groups and the result hold every value, so the extra space is O(n).
