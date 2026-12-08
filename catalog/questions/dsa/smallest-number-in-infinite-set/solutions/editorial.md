## Keep the numbers put back in a set

Only numbers that were taken out and then put back need storage. Keep a counter for the smallest number never taken out, and a set of the numbers put back. `pop_smallest` takes the smallest number in the set if one is waiting, and otherwise uses the counter and moves it on. `add_back` stores the number only if it is below the counter and not already waiting.

Finding the smallest waiting number means scanning the set, so a call costs time proportional to how many numbers are waiting. With at most 1000 calls in total, the scan is at most 1000 steps per call, which is fast. This approach is correct and is enough for these limits. The cost is O(b) per pop, where b is how many numbers are waiting, and O(b) space.

## Keep a heap of the numbers put back

The same idea with a min-heap. The heap holds the numbers put back, smallest on top, so `pop_smallest` takes the top in O(log b). A set of the same numbers blocks duplicates in O(1). Every number in the heap is below the counter, so when the heap is not empty its top is smaller than anything the counter would give. Taking the heap top first is always correct.

`add_back` does nothing if the number is at or above the counter, since it is still in the set, or already in the heap. When a number leaves the heap, its flag is cleared, so it can be put back later.

On the first example, the counter starts at 1. Adding 4 does nothing. Two pops give 1 and 2, and the counter is at 3. Adding 1 puts 1 in the heap. The next three pops take 1 from the heap, then 3 and 4 from the counter.

Each call costs O(log b) time for the heap version, and the space is O(b).
