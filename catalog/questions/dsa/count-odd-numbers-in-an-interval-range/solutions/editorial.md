## Visit every number

Start at `low`, look at each number up to `high`, and count the odd ones. This is correct, and it is simple to write. But the range can hold up to a billion numbers, so the loop does a billion steps: O(high - low) time, O(1) space. It is too slow at the top of the limits.

## Count up to each end

Odd numbers alternate with even ones, so the odd numbers from 0 up to any whole number `x` are `(x + 1) // 2`. For `x = 15` that is 8: the odd numbers 1, 3, 5, 7, 9, 11, 13 and 15.

The odd numbers inside `[low, high]` are the odd numbers up to `high`, minus the odd numbers up to `low - 1`. The second count is `low // 2`, because it is `(low - 1 + 1) // 2`.

On `low = 10`, `high = 15`:

- Odd numbers up to 15: `(15 + 1) // 2 = 8`.
- Odd numbers up to 9: `10 // 2 = 5`. Those are 1, 3, 5, 7 and 9.
- Difference: `8 - 5 = 3`, the numbers 11, 13 and 15.

The answer is computed with two divisions: O(1) time, O(1) space.
