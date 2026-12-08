## Scan for the next free dry day

Go through the days in order. A rain on a lake that is already full needs a dry day in the gap since that lake's last rain. Walk that gap from left to right and claim the first dry day that nobody has claimed yet. If the walk finds none before the repeat rain, the answer is empty. This is correct, because each repeat rain takes the earliest dry day it can use. But each walk can cover most of the list, so the time is O(n^2), with O(n) space.

## Match each repeat rain to the earliest free dry day

Store the indexes of the dry days in a sorted list. Keep a union-find over that list, where a claimed dry day points at the next one. For a repeat rain on a lake, binary search for the first dry day after the lake's last rain, follow the union-find to the first unclaimed one, and claim it if it comes before this rain. Each claim takes almost constant time after the search, so the total is O(n log n) time and O(n) space.

Walkthrough on `rains = [3, 0, 4, 3, 0, 4]`. The dry days are indexes 1 and 4.

- Index 3 rains on lake 3 again. Its last rain was at index 0, so the first dry day after it is index 1. Claim it: dry lake 3.
- Index 5 rains on lake 4 again. Its last rain was at index 2, so the first unclaimed dry day after it is index 4. Claim it: dry lake 4.

The answer is `[-1, 3, -1, -1, 4, -1]`. Any dry day nobody claims gets a lake number above the largest rain, which never fills.
