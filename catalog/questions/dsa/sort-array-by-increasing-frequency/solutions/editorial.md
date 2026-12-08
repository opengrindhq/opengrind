## Count, then sort by count and value

Count how many times each value appears, in one pass over the list. Then sort the list with a two-part key: the value's count first, and the negated value second, so that among equal counts the larger value comes first. Equal keys sit next to each other, so every copy of a value ends up together.

Walk through the second example, `nums = [7, 3, 7, 0]`:

| Value | Count | Key (count, -value) |
|---|---|---|
| 7 | 2 | (2, -7) |
| 3 | 1 | (1, -3) |
| 0 | 1 | (1, 0) |

In key order the entries are (1, -3), then (1, 0), then (2, -7) twice. The answer is `[3, 0, 7, 7]`. The 3 comes before the 0 because -3 is less than 0.

Counting takes O(n) time and O(n) space for the table. The sort takes O(n log n) time. With at most 100 values, both steps are quick.
