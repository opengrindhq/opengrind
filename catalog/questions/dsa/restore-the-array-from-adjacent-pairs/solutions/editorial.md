## Scan the pairs for each step

The pairs describe a single row: each value has one or two neighbours, and the two ends have only one. So the row can be rebuilt by following the pairs from one end.

To find the ends, count how many pairs each value appears in by scanning the whole list. Start from the smaller value that appears once. At each step, scan the pairs again for a pair that contains the current value and whose other value is not the one just left. That other value is the next one in the row.

This is correct. But every step scans all n - 1 pairs, so the walk costs O(n²) in total. At 100,000 values that is too slow.

## Neighbour lists, walk from the smaller end

Store the neighbours of every value in a map, with one list per value. This takes one pass over the pairs.

The two ends are the values whose list has one entry. Start from the smaller of the two, so the answer begins with the smaller end as the statement asks. Then at each value, step to the neighbour that is not the value just left. Stop when the row has n values.

Each value is visited once and each step is a constant amount of work, so the whole walk is O(n) in time and space.

Walk through the first example, `[[7, 3], [3, 9], [9, -1]]`. The neighbour lists are 7: [3], 3: [7, 9], 9: [3, -1] and -1: [9]. The ends are 7 and -1, and the smaller is -1. Start there, then step to 9, then to 3 (the neighbour of 9 that is not -1), then to 7. The answer is -1, 9, 3, 7.
