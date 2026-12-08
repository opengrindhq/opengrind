## Slide each value into place

Walk through the list from left to right. Each value moves left past every larger value already in the sorted front part, then drops into its gap. This is correct on any input and needs no extra memory, but on 50,000 values in the worst order it does about 1.25 billion moves: O(n²) time, O(1) space. That is too slow for the limit.

## Heap sort

Build a max-heap inside the list. In a max-heap every parent is at least as large as its children, so the largest value sits at the top. Build it by sifting down each parent, starting from the last one and working back to the front.

Then repeat n − 1 times: swap the top with the last value of the unsorted part, shrink that part by one, and sift the new top down. Each sift takes O(log n) steps, so the whole sort takes O(n log n) time and O(1) extra space.

Walk through `[4, -2, 9, 0]`. Building the heap sifts `-2` down (it swaps with `0`) and `4` down (it swaps with `9`), giving `[9, 0, 4, -2]`. Now the top `9` goes to the end, and the heap of three is `[-2, 0, 4]`. Sifting makes `[4, 0, -2]`, and `4` goes to the end. Then `0` and `-2` finish: the list ends as `[-2, 0, 4, 9]`.

Heap sort uses O(n log n) time and O(1) extra memory, which meets the requirement in the statement. A merge sort is also O(n log n), but it needs O(n) extra memory.
