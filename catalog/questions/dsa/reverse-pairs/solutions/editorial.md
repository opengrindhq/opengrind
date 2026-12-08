## Check every pair

For each position `i`, compare the number there with every later number `nums[j]`. Count the pair when `nums[i] > 2 * nums[j]`. This is correct and needs no extra space, but it does about n²/2 comparisons: O(n²) time, O(1) space. With 50,000 numbers that is over a billion comparisons, so it is too slow.

## Merge sort that counts crossing pairs

Split the array into two halves. Count the reverse pairs inside the left half and inside the right half, sorting each as you go. Then count the pairs that cross the middle, with one number on each side. Finally merge the two sorted halves.

Once both halves are sorted, the crossing count is easy. For each left number, the right numbers that qualify are the ones at the start of the sorted right half, up to a limit. The limit grows as the left numbers grow, so one pointer that only moves forward finds every qualifying right number. Merging then gives a sorted block for the level above.

Repeat this for blocks of size 1, 2, 4 and so on, so each pair is counted once. The time is O(n log n) and the space is O(n).

Take `[5, 1, 6, 2]`. The halves are `[5, 1]` and `[6, 2]`. Inside the left half, 5 is more than twice 1, so one pair. Inside the right half, 6 is more than twice 2, so one pair. Sorted, the halves are `[1, 5]` and `[2, 6]`. Across the middle, the left 5 is more than twice the right 2, and nothing else qualifies, so one pair. The total is 3.
