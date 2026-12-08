## Reverse the second half and compare

A palindrome matches itself from both ends toward the middle. So you only need to check the first half against the second half, read backwards.

First find the middle. Move a fast pointer two nodes per step and a slow pointer one node per step. When the fast pointer reaches the end, the slow pointer is at the middle.

Next reverse the list from the slow pointer onwards, in place. Now the reversed part starts at the tail and runs toward the middle, so you can walk it alongside the head.

Walk the head and the reversed tail together, comparing values. If any pair differs, the answer is `false`. If the reversed tail runs out first, every pair matched, so the answer is `true`. For an odd length, the middle node sits in the reversed tail and is compared with itself at the end, which is harmless.

Take `[1, 2, 3, 2, 1]`. The slow pointer stops at the middle `3`. Reversing from there gives `1, 2, 3`. Comparing with the head gives `1 = 1`, `2 = 2`, `3 = 3`, so the answer is `true`.

Each step of the search, the reversal and the comparison touches each node a bounded number of times, so the time is O(n). The reversal happens in place, so the extra space is O(1).

Comparing only the outer values misses a mismatch inside, and reading the second half forwards compares the wrong pairs.
