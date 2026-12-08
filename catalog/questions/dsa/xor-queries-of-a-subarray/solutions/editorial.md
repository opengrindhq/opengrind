## XOR each range directly

For each query, start a running value at 0 and XOR in every value from `left` to `right`. XOR is the operation the answer asks for, so this is correct. Each query takes up to `n` steps, and there are up to `q` queries, so this is O(n × q) time and O(1) extra space.

With 30,000 values and 30,000 queries that is far too much work, and it repeats the same XORs over and over for overlapping ranges.

## Prefix XOR, then combine two prefixes

Store `prefix[i]`, the XOR of all values before position `i`. `prefix[0]` is 0. Then the XOR of the values from `left` to `right` is `prefix[right + 1] XOR prefix[left]`. The values before `left` appear in both prefixes, and XOR-ing a value with itself gives 0, so they cancel and only the range is left.

Building the prefixes takes one pass, and each query is then a single XOR of two stored numbers. The total is O(n + q) time and O(n) extra space.

Walking through `arr = [7, 1, 12, 3, 6, 2]`:

| Position `i` | 0 | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|---|
| `prefix[i]` | 0 | 7 | 6 | 10 | 9 | 15 | 13 |

- Query `[1, 4]`: `prefix[5] XOR prefix[1]` is `15 XOR 7`, which is 8.
- Query `[5, 5]`: `prefix[6] XOR prefix[5]` is `13 XOR 15`, which is 2.

The answers are `[8, 2]`, matching the values worked out one by one.
