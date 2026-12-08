## Try every start position

For each start, add one letter at a time to the right. Keep a count for each letter and the best count in the substring. The changes needed are the length minus that best count. Stop as soon as the changes go over `k`, because adding letters never lowers the changes needed. Keep the longest valid length seen.

This is correct. But on a string of 100,000 letters where the budget is large, each start can run almost to the end of the string, which is O(n²) work. That is too slow.

## One window that moves along the string

Keep a window `[left, right]` and a count for each letter in it. Add the letter at `right`, and update the best count seen so far. If the changes needed, which are the window length minus that best count, go above `k`, drop the letter at `left` and move `left` one step. The window never shrinks by more than one at a time.

Take `XXYXZ` with `k = 1`. The window grows to `XXYX`, which needs one change (the Y). Adding Z makes the window need two changes, so the left end moves by one, leaving `XYXZ`. The best count stays at 3, left over from the earlier window, so the window stays at length 4: `XYXZ`. The answer is `5 - 1 = 4`.

The best count never goes down. That is safe: a window whose count is below the best can never be longer than the answer already found, so it does not matter that the count is stale. The left end moves at most n times, so the whole walk is O(n) time and O(1) space, because there are only 26 letters.
