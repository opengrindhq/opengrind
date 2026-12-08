## Simulate the row

Write out the numbers from 1 to n, and make each pass as described. A pass from the left keeps every other number starting from the second. A pass from the right keeps every other number counting back from the second to last. Repeat, alternating directions, until one number is left.

Each pass halves the row, so the total work is O(n) time and O(n) space. That is fine for a few thousand numbers. For a billion, the row itself will not fit in memory, so this is only a way to check small cases.

## Track the first survivor and the gap

After each pass the survivors are still evenly spaced. So instead of the row, track two numbers: `head`, the value of the first survivor, and `step`, the gap between neighbours. Start with `head = 1` and `step = 1`.

Each pass halves the count and doubles the gap. A pass from the left always removes the first survivor, so `head` moves forward by one gap. A pass from the right removes the first survivor only when the count is odd, so `head` moves only in that case.

Walk through `n = 10`:

- The count is 10. A pass from the left removes the first survivor, so `head` becomes 2, and the gap becomes 2. The count becomes 5.
- The count is 5, which is odd. A pass from the right removes the first survivor, so `head` becomes 4, and the gap becomes 4. The count becomes 2.
- The count is 2. A pass from the left removes the first survivor, so `head` becomes 8, and the gap becomes 8. The count becomes 1.

The answer is 8. The simulation gives the same survivors: 2, 4, 6, 8, 10, then 4, 8, then 8.

Each pass halves the count, so there are about log2(n) passes: O(log n) time and O(1) space.
