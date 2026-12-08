## Try every arrangement

Four digits can fill the four slots of HH:MM in at most 24 ways (4 × 3 × 2 × 1). The count is fixed and small, so checking every arrangement is quick and complete. No shortcut is needed.

For each arrangement, read the first two digits as the hour and the last two as the minute. Keep it only if the hour is at most 23 and the minute is at most 59. Among the valid times, keep the largest. Each part is written with two digits, so the text order matches the clock order, and a plain string comparison finds the latest time.

Walk through example 1, with digits 7, 4, 1, 0. The hour 17 leaves 4 and 0 for the minute, and 40 beats 04. No other valid hour from these digits is later than 17: hours that start with 7 or 4 are past 23. The answer is 17:40.

If no arrangement is valid, the answer stays the empty string. Example 3, with digits 6, 6, 7, 7, has none, because every hour would start with 6 or 7.

Complexity: at most 24 checks, each of constant work, so O(1) time and O(1) space.
