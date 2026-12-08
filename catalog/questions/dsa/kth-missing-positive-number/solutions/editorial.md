## Count up, skipping listed numbers

Walk the positive numbers from 1 upward. Keep a set of the listed numbers. Each number that is not in the set is missing, so count it. Stop when the count reaches `k`.

The walk visits every missing number up to the answer, so it takes O(n + k) time and O(n) space for the set. That is fast enough at these limits, but it does more work than needed.

## Search for the gap

Look at one entry, `arr[i]`. Below it sit `arr[i] - 1` positive numbers, and `i` of them are listed. So `arr[i] - (i + 1)` numbers are missing below it. Along the list this count never goes down, because the list is strictly increasing.

Find the first entry whose missing count reaches `k`. Test the middle entry, then keep the half that holds the answer. If `lo` entries sit before that point, the answer is `k + lo`, since those entries are all listed.

On the second example, `arr = [1, 6, 7]` and `k = 4`. The missing counts below each entry are `1 - 1 = 0`, `6 - 2 = 4` and `7 - 3 = 4`. The first entry that reaches 4 is at index 1, with one entry before it. The answer is `4 + 1 = 5`. The missing numbers are 2, 3, 4, 5, so the fourth one is 5.

The search takes O(log n) time and O(1) space.
