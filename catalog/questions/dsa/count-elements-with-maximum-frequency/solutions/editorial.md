## Recount for every position

Take each position in turn and scan the whole list to count how many times its value appears. Keep the highest of those counts. Then count the positions whose own count equals that highest one.

Each value that reaches the top count has one position for every occurrence, so the number of matching positions is exactly the total the question asks for. The method is correct, but for each position it scans the whole list again. That is O(n²) time and O(n) space for the list of counts. With at most 100 numbers that is only about ten thousand steps, so this is fine here.

## Tally once, then add the top counts

Walk the list once and keep a count for every value in a map. Then take the largest count. Every value whose count equals that largest one adds its full count to the answer.

On the first example, `nums = [5, 5, 9, 9, 9, 2, 2]`:

| Value | Count |
|---|---|
| 5 | 2 |
| 9 | 3 |
| 2 | 2 |

The largest count is 3. Only 9 reaches it, so the answer is 3.

If two values tie at the top, both add their counts. The second example, `[7, 7, 8, 8]`, has two values with a count of 2, so the answer is 2 + 2 = 4.

This takes O(n) time, one pass to build the counts and one pass over them, and O(n) space for the map.
