## Try every triple

Take every set of three different positions, add the three values, and keep the sum that is closest to the target. Measure closeness as the absolute difference from the target.

This is correct, and the code is short. But a list of 500 values has about 20 million triples, so the cost is O(n³) time and O(1) space. It is correct at every size here, but the work grows fast with the list.

## Sort, fix one value, and move two pointers

Sort the values first. Then for each first value at position `i`, put a left pointer just after it and a right pointer at the end. Look at the sum:

- If it is below the target, the left pointer moves up. Every sum that keeps the right pointer and uses a smaller left value is no larger, so it can't do better.
- If it is above the target, the right pointer moves down, for the same reason.
- If it equals the target, return it at once.

Keep the closest sum seen so far.

Take `[4, -6, 9, 2, 1]` with a target of 8. Sorted, it is `[-6, 1, 2, 4, 9]`. For the first value -6, the pointers start at 1 and 9. The sum is 4, too small, so the left pointer moves: 5, then 7, which is closest so far. The pointers then meet. Later first values find nothing closer, so the answer is 7.

This takes O(n²) time, since there are n first values and each scan takes O(n) steps. The space is O(1) apart from the sort.
