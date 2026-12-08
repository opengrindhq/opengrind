## Rebuild the running XOR for each element

Walk the positions in order. For position `i`, XOR together every element found so far. That running value is `pref[i - 1]`. The next element is whatever XOR-ed with it gives `pref[i]`, so it is `pref[i] ^ running`.

This is correct, but each position rebuilds the whole running value from scratch. With `n` positions that is about `n²/2` steps: O(n²) time and O(n) space.

## XOR each prefix with the one before it

Two neighbouring prefixes both include the same earlier elements. XOR cancels any value it meets twice, so `pref[i] ^ pref[i - 1]` removes everything before position `i` and leaves exactly `arr[i]`. The first element has no earlier prefix, so it is `pref[0]` itself.

Walk the first example, `pref = [7, 4, 1, 6]`:

| `i` | `pref[i]` | `pref[i - 1]` | `arr[i]` |
|---|---|---|---|
| 0 | 7 | none | 7 |
| 1 | 4 | 7 | 4 ^ 7 = 3 |
| 2 | 1 | 4 | 1 ^ 4 = 5 |
| 3 | 6 | 1 | 6 ^ 1 = 7 |

The hidden array is `[7, 3, 5, 7]`.

One pass, with the result array as the only extra space: O(n) time and O(n) space.
