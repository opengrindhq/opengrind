## Measure against every value

For each position, add the difference to every other value. That is correct and simple, but it is a double loop over the array: O(n²) time and O(n) space for the result. With 100,000 values that is about 10 billion steps, which is too slow.

## Split the values at the position

The array is sorted, so at position `i` the values before it are all at most `nums[i]`, and the values after it are all at least `nums[i]`. Their differences have known signs:

- Before `i`: each contributes `nums[i] - nums[j]`. Together that is `i × nums[i]` minus the sum of the values before `i`.
- After `i`: each contributes `nums[j] - nums[i]`. Together that is the sum of the values after `i` minus `(n - i - 1) × nums[i]`.

Walk left to right and keep two sums: the total of the whole array, and the running total of the values seen so far. Each position then costs a few multiplications and subtractions, and the running total grows by one value. The whole pass is O(n) time, and the space is O(n) for the result.

Walk through `[4, 7, 9, 9]`. The total is 29.

- Position 0 (value 4): nothing before it. After it the sum is 25 over 3 values, so 25 − 3 × 4 = 13.
- Position 1 (value 7): before it, 1 × 7 − 4 = 3. After it, the sum is 18 over 2 values, so 18 − 2 × 7 = 4. Total 7.
- Position 2 (value 9): before it, 2 × 9 − 11 = 7. After it, 9 − 9 = 0. Total 7.
- Position 3 (value 9): the last position gives 7 the same way.

The answer is `[13, 7, 7, 7]`.
