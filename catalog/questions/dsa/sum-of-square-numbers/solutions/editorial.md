## Walk inward from zero and the root

The largest useful value for b is the root of c, because a value larger than that has a square above c. Start a at 0 and b at that root. While a is no larger than b, compare the total of their squares with c.

- If the total is exactly c, the answer is yes.
- If the total is too small, a has to grow. Moving b down would only make the total smaller, so a is the pointer to move.
- If the total is too large, b has to shrink. Moving a up would only make the total larger.

Moving the pointer that is wrong for the direction never skips a valid pair. When the total is too small, every pair that uses the current a and a smaller b is smaller still, so none of them can match. The same holds for the other direction.

Walk through c = 10. The root of 10 is 3, so b starts at 3 and a at 0. The total is 0 + 9 = 9, which is too small, so a moves up to 1. The total is now 1 + 9 = 10, which matches. The answer is yes.

Each step moves one pointer by one, and the two pointers start about the root of c apart. So the time is O(sqrt(c)), and the space is O(1).

## Try every pair

Try every value of a from zero up to the root of c, and for each one, every value of b up to the same root. Check whether the total equals c. This is correct, because it tests every possible pair.

But the number of pairs grows like c itself. For c near 2 billion, that is billions of checks, which is far too slow for the largest tests.
