## Add up every ball's walk for each box

For box `i`, every ball at position `j` needs `|i - j|` moves to reach it. Add those up for each box. This is correct and simple, but it looks at every ball for every box, so the time is O(n²) with up to 2,000 boxes. That is about 4 million steps, which is still fine for a judge in most languages. Space is O(n) for the list of ball positions.

## Shift the target one box at a time

Work out the cost for box 0 directly, by adding each ball's position. Then move the target one box to the right, one step at a time.

When the target moves from box `i - 1` to box `i`, every ball on the left (at or before box `i - 1`) takes one more step. Every ball on the right (at or after box `i`) takes one step less. So the cost changes by `left - right`, where `left` counts the balls before the target and `right` counts the balls from box `i` on.

Keep `left` as a running count. Use `right = total - left`, where `total` is the number of balls.

Walkthrough on `boxes = "1010"`, which has balls in boxes 0 and 2. The cost for box 0 is 0 + 2 = 2. Moving to box 1: `left` is 1 (the ball in box 0), `right` is 1 (the ball in box 2), so the change is 1 - 1 = 0, and the cost stays 2. Moving to box 2: `left` is 1, `right` is 1 again, and the cost stays 2. Moving to box 3: `left` is 2, `right` is 0, so the cost rises by 2 to 4. The answer is `[2, 2, 2, 4]`.

Time is O(n): one pass to find the cost for box 0, then one pass along the boxes. Space is O(n) for the answer.
