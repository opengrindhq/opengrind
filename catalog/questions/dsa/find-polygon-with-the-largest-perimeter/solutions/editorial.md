## Sort and recompute prefix sums from scratch

To test whether an element `nums[i]` can be the longest side of a polygon, we must verify if the sum of all smaller sides strictly exceeds `nums[i]`. If we sort the array and re-sum the prefix `nums[0...i-1]` from scratch for each candidate `i`, summing takes `O(i)` time per element. Across `n` elements, this requires `O(n^2)` time, which times out on large inputs.

## Sort and maintain a running prefix sum

A polygon with longest side `L` is valid if and only if the sum of its other sides strictly exceeds `L`. Because all side lengths are positive integers, including every available element smaller than `L` maximizes both the sum of the remaining sides and the resulting perimeter without increasing `L`.

Therefore, we only need to consider contiguous prefixes of the sorted array. By sorting `nums` in non-decreasing order and tracking a single `running_sum` of all preceding elements, we can test each element in `O(1)` time:

1. If `running_sum > nums[i]`, the prefix from index `0` through `i` forms a valid polygon. We update our candidate perimeter to `running_sum + nums[i]`.
2. Add `nums[i]` to `running_sum` and proceed to the next element.

Because the array is sorted, `running_sum > nums[i]` cannot hold for indices `0` or `1`, automatically guaranteeing that any valid polygon has at least 3 sides.

Walk through the first example with `nums = [2, 1, 2, 7, 3]`:

1. Sort the numbers: `[1, 2, 2, 3, 7]`.
2. `x = 1`: `running_sum = 0`. Not valid. `running_sum` becomes `1`.
3. `x = 2`: `running_sum = 1 <= 2`. Not valid. `running_sum` becomes `3`.
4. `x = 2`: `running_sum = 3 > 2`. Valid 3-sided polygon, perimeter `3 + 2 = 5`. `running_sum` becomes `5`.
5. `x = 3`: `running_sum = 5 > 3`. Valid 4-sided polygon, perimeter `5 + 3 = 8`. `running_sum` becomes `8`.
6. `x = 7`: `running_sum = 8 > 7`. Valid 5-sided polygon, perimeter `8 + 7 = 15`. `running_sum` becomes `15`.

The largest perimeter is `15`.

### Complexity

- **Time Complexity:** Sorting takes `O(n log n)`. The single pass takes `O(n)`. Total time is `O(n log n)`.
- **Space Complexity:** `O(1)` auxiliary space beyond the sorting buffer.
