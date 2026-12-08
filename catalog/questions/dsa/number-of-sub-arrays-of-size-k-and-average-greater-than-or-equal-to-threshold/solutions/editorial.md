## Add up every run

A run of `k` numbers has an average of at least `threshold` exactly when its sum is at least `k × threshold`. So there is no need to divide. For each start position, add up the `k` numbers from there and count the run if the sum reaches the target.

This is correct. But each run is added from scratch, so the total work is O(n × k) time, with O(1) extra space.

## Slide one running total along the array

Neighbouring runs share all but two numbers. The run starting at position `i + 1` is the run starting at `i`, minus `arr[i]` on the left, plus `arr[i + k]` on the right. So one running total can move along the array.

Take the second example: `arr = [10, 10, 1, 10]`, `k = 2`, `threshold = 5`. The target is `2 × 5 = 10`.
- The first run `[10, 10]` has a sum of 20, which reaches 10. Count 1.
- Move right: take away the 10 on the left and add the 1 on the right. The sum is 11, which reaches 10. Count 2.
- Move right again: take away the second 10 and add the last 10. The sum is still 11, which reaches 10. Count 3.

Three runs qualify, so the answer is 3. Each run costs one subtraction and one addition, so the time is O(n) and the space is O(1).
