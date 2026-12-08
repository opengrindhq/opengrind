## Scan to the right for each person

For each person `i`, walk right over `j = i+1, i+2, ...`. Keep the tallest height passed so far. Person `j` is visible from `i` when the shorter of the two is taller than that tallest height. Then update the tallest height and move on.

This checks every pair once from the left, so it is correct. It is O(n²) time and O(1) extra space. With 100,000 people it is far too slow.

## Monotonic stack from the right

Walk from the right end. Keep the people already passed on a stack, with the shortest on top. Their heights go up from top to bottom.

When a new person arrives, look at the top of the stack:

- Anyone on top who is shorter than the new person is visible from them. Pop each one and count it. Such a person can never be seen by anyone further left past the new person, because the new person blocks them. So each person is popped once.
- The first person left on top is taller than the new person. The new person sees that one too, since everyone between them is shorter. Count it, and stop.

Then push the new person onto the stack.

Take `3, 1, 5, 4`:

| Person | Height | Popped | Taller one left on top | Answer |
|---|---|---|---|---|
| 3 | 4 | none | none | 0 |
| 2 | 5 | 4 | none | 1 |
| 1 | 1 | none | 5 | 1 |
| 0 | 3 | 1 | 5 | 2 |

The answer is `[2, 1, 1, 0]`.

Each person is pushed once and popped at most once, so the work is O(n) time and O(n) space for the stack.
