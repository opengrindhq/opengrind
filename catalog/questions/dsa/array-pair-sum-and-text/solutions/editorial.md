## Store the array, total both, join with commas

Keep the array the constructor gets, and never change it.

`add(other)` totals this array in one pass and the other array in another, then returns the two totals added. An empty array totals zero, so it needs no special case. The answer is a plain integer, not a new instance. Adding an instance to itself counts each element twice, which is what the sum of both arrays means.

`to_string()` writes the values in order with a comma between each neighbouring pair, then wraps them in square brackets. Most languages have a join that does exactly this. A comma only between values means three values get two commas, one value gets none, and an empty array prints as `[]`. Writing a comma after every value and cutting the last one off breaks on the empty array: the cut removes the opening bracket instead.

Neither method writes to the stored array. So an instance can be added and printed any number of times, in any order, and always gives answers from the array it was built with.

With at most `1000` values in each array, the sums stay within about `2 * 10^9`, which fits in a 32-bit int.

Time: `O(n + m)` for `add`, where `n` and `m` are the two arrays' lengths, and `O(n)` for `to_string`. Space: `O(1)` extra for `add`, and `O(n)` for the text.

If many adds were made with the same instance, its total could be worked out once in the constructor. Here the limits are small, so totalling on each call is fine.

### Walkthrough

Example 1 builds an instance from `[3, -1, 4]`.

| Call | Work | Returns |
|---|---|---|
| `ArrayWrapper([3, -1, 4])` | store the array | null |
| `add([2, 7])` | this total `3 - 1 + 4 = 6`, other total `2 + 7 = 9`, `6 + 9` | `15` |
| `to_string()` | values `3`, `-1`, `4` with commas between, in brackets | `"[3,-1,4]"` |

The stored array is still `[3, -1, 4]` after both calls.
