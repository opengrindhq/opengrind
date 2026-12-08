## Extend every starting point

Fix a starting position and walk to the right, one value at a time. Keep the smallest value seen so far: that is the smallest value of the piece that ends here. Add it to the total, then move on. Doing this for every starting position covers every piece exactly once. The total is taken modulo 10^9 + 7 at the end.

It is correct and simple, but it visits about 4.5 × 10^8 pairs of positions for 30,000 values. That is far too many steps for the limit, so the time is O(n²).

## Count each value's reach with a monotonic stack

Every piece has exactly one smallest value, so think of each value as owning the pieces in which it is the smallest. For a value at position i, count the starts it can pair with: going left, it owns the pieces until it meets a strictly smaller value. Count the ends it can pair with: going right, it owns them until it meets a smaller or equal value. The tie rule means a piece with two equal smallest values is owned only by the rightmost one.

Both counts come from one stack pass each. The stack holds positions with increasing values, and the entry left under a position is its nearest smaller neighbor. The contribution of position i is `arr[i] × left × right`. Summing these gives the answer in O(n) time and O(n) space.

Walk through `arr = [2, 1]`. Going left to right, position 0 (value 2) has nothing smaller before it, so its left count is 1. Position 1 (value 1) pops the 2, so its left count is 2. Going right to left, position 1 has nothing smaller after it, so its right count is 1. Position 0 (value 2) finds the value 1 on top of the stack, which is not larger than 2, so its right count is 1 − 0 = 1. The contributions are 2 × 1 × 1 = 2 and 1 × 2 × 1 = 2, which add to 4.
