## Rebuild both slopes for every top

Try each position as the top of the mountain. The left side has to climb strictly up to it, and the right side has to fall strictly from it. For each top, find the longest climb ending there and the longest fall starting there, and keep the best total. A top needs at least one value on each side, so skip the first and last positions.

Each top costs a fresh search of the positions around it, so the whole run is O(n³) time. It is correct, but with 1,000 values it is far too slow.

## Save each side once

Work out the climb ending at every position once, scanning from the left. Work out the fall starting at every position once, scanning from the right. Each position compares itself with the positions before (or after) it, so this takes O(n²) time and O(n) space.

A top at position i with a climb of length up and a fall of length down gives a mountain of up + down − 1 values. Keep the largest, and the answer is n minus that.

## Binary search on the smallest tails

The climbs can be found faster. Keep a list where entry k is the smallest value that ends a strictly rising run of length k + 1. For a new value, find the first entry that isn't smaller than it. Its position plus one is the length of the longest climb ending at the new value, and the value takes that entry's place. The list stays sorted, so each search is a binary search. Total: O(n log n) time and O(n) space.

Walk through `nums = [2, 9, 4, 4, 1, 3]`. The climbs ending at each position are 1, 2, 2, 2, 1, 2. The falls starting at each position are 2, 3, 2, 2, 1, 1. Only the top 9 at position 1 is worth a closer look: 2 + 3 − 1 = 4 values kept, which are 2, 9, 4 and 1. The other tops give 3 at most. So the answer is 6 − 4 = 2.
