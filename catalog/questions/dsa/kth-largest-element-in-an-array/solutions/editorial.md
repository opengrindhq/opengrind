## Sort, then pick

Sort the values from largest to smallest. The kth largest is then at position `k - 1`, counting from zero. Repeated values stay in the list, so each copy takes its own place.

Sorting costs O(n log n) time and O(n) space for the sorted copy. It is simple and correct, but it orders every value when only one is needed.

## Keep the k largest in a heap

Keep a heap of at most `k` values, with the smallest of them on top. Go through the array. While the heap has fewer than `k` values, push each one. After that, a new value only matters if it beats the top, because the top is the smallest of the `k` largest seen so far. When it does, replace the top with it.

At the end, the heap holds the `k` largest values, and its top is the kth largest.

Take `[8, 3, 6, 1, 10]` with `k = 2`. Push 8, then 3, so the heap is `[3, 8]`. Next, 6 beats the top 3, so the heap becomes `[6, 8]`. Then 1 does not beat 6 and is skipped. Then 10 beats 6, so the heap becomes `[8, 10]`. The top is 8.

Each value costs O(log k) at most, so the time is O(n log k). The heap holds `k` values, so the space is O(k).
