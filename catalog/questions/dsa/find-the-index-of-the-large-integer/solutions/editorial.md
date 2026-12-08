## Scan every position against the first

Compare position 0 with each other position, one comparison at a time. The first position that compares larger is the answer, because only the large value is bigger than the rest. This is correct, and it is fine for a short array. But a long array needs one comparison per position, which is far more than the limit of 20 comparisons. O(n) comparisons, O(1) space.

## Keep the half with the larger sum

Every comparison can throw away half the array. Split the current range into two halves of equal size. Only one half can hold the large value, and that half has the bigger sum, because it swaps one common value for the larger one. Keep that half and repeat.

When the length is odd, the middle position has no partner. Leave it out of both halves. If the two sums are equal, the large value must be the middle position, and it can be returned at once. Otherwise the half with the bigger sum is kept, and the search goes on with the range that does not include the middle.

With at most 5 * 10^5 values, the range halves about 18 times, so the search uses at most about 18 comparisons. O(log n) time, O(1) space.

On the first example, `reader = [2, 2, 5, 2]`, the range is the whole array. The left half (2 and 2, sum 4) is smaller than the right half (5 and 2, sum 7), so the search keeps indices 2 and 3. Then the left single value (5) is bigger than the right (2), so index 2 is the answer. That is 2 comparisons.
