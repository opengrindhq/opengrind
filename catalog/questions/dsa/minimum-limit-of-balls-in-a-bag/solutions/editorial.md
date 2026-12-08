## Try each limit in order

Pick a limit L, the most balls any bag may hold at the end. For one bag of a balls, the splits needed to get every piece to L or fewer is (a − 1) // L. Add that up over all bags. If the total fits the budget, L works.

Start at L = 1 and go up one at a time until some L fits. The answer is never above the largest bag, since that limit needs no splits at all. The work is one pass over the bags for each limit tried, so O(n · max(nums)) time. That is far too slow when the bags hold up to a billion balls.

## Search on the answer

If a limit L works, every bigger limit works too, because a bigger limit never needs more splits. So the limits that work form a range that stops at the answer. That lets us search for the smallest one by halving.

Keep a low and a high end, starting at 1 and at the largest bag. Test the middle. If it fits, the answer is at or below it, so move the high end down to it. If it does not fit, move the low end just above it. Each test is a pass over the bags, and the range halves each time, so the work is O(n log(max(nums))) time and O(1) space.

Walk through `nums = [7, 4]` with a budget of 3. The range starts at 1 to 7. The middle 4 needs 1 + 0 = 1 split, so the high end moves to 4. The middle 2 needs 3 + 1 = 4 splits, too many, so the low end moves to 3. The middle 3 needs 2 + 1 = 3 splits, which fits, so the high end moves to 3. The low and high ends meet at 3, which is the answer.
