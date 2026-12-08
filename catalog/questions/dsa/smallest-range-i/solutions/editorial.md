## Spread minus two k

Only the smallest and the largest values set the spread. Find both in one pass.

The largest value can move down by `k`, and the smallest can move up by `k`. Together they take `2k` off the spread. Every value in between can then be moved into the same window, so nothing else limits the result. The answer is the spread minus `2k`.

If `2k` is bigger than the spread, the two ends have met, and the answer is 0. A spread can't be negative, so take the larger of the result and 0.

Take `[2, 12, 6, 3]` with `k = 2`. The smallest is 2 and the largest is 12, so the spread is 10. Subtract `2 * 2 = 4` to get 6. The values can be placed in the window from 4 to 10: 2 moves up to 4, 12 moves down to 10, 6 is already inside the window, and 3 moves up by 1 to land on 4.

Finding the smallest and largest takes one pass over the list. The time is O(n), where n is the length of the list. The space is O(1).
