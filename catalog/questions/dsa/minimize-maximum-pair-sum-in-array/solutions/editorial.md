## Sort, then pair the smallest with the largest

Sort the values. The largest value has to share a pair with something, and the smallest partner it can have is the smallest value available. Pair the largest with the smallest, then the next largest with the next smallest, and so on. This keeps every large value next to a small one, so no pair sum is bigger than it has to be. The answer is the largest of the pair sums.

Sorting costs O(n log n) time and makes a sorted copy, so the space is O(n). The pairing itself is one pass over the first half of the sorted list.

Walkthrough on `nums = [1, 4, 2, 9]`. Sorted, the list is 1, 2, 4, 9. The first pair is 1 with 9, which sums to 10. The second pair is 2 with 4, which sums to 6. The largest sum is 10, so the answer is 10.

Pairing neighbours after sorting would give 1 with 2 and 4 with 9, and the largest sum would be 13. That is why the pairs have to come from the two ends.
