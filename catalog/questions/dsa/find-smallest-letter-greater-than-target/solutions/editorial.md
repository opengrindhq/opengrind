## Scan from the start

The list is sorted, so the first letter greater than the target is the answer. Walk the list in order and stop at the first one. If nothing is greater, the answer wraps to the first letter.

This is O(n) time and O(1) space. It is correct, and at up to 10,000 letters it is quick. It does more work than needed.

On `letters = [a, b, d, g]` with `target = e`: check `a`, `b` and `d`, which are not after `e`. Then `g` is after `e`, so the answer is `g`.

## Binary search for the first greater letter

Because the list is sorted, every letter up to some point is at or before the target, and every letter from that point on is after it. The point where it switches is the answer. Binary search finds it by halving the range.

Keep `low` and `high` around the range. At the middle position, if the letter is at or before the target, the answer lies to the right, so move `low` past it. Otherwise the answer is at this position or to the left, so move `high` onto it. Compare with "at or before" so the target itself never counts as an answer.

On the same list, with `target = e`: `low = 0`, `high = 4`. The middle is index 2, `d`, which is not after `e`, so `low` becomes 3. The middle of 3 to 4 is index 3, `g`, which is after `e`, so `high` becomes 3. The range is now empty, and the answer is index 3, `g`.

If `low` ends at the length of the list, no letter is after the target. Use `low % length` to wrap to the first letter.

This is O(log n) time and O(1) space.
