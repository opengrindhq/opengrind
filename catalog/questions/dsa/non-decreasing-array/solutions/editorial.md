## Remove each value in turn

Changing one value is the same as removing it and checking what is left. A removed value can be replaced by any number that fits between its two neighbours, and that is possible exactly when the neighbours are in order. So for each position, remove the value there and check that the rest is non-decreasing. If one check passes, the answer is `true`.

Each check scans the list again, so this is O(n^2) time, and O(n) space for the copy made by each check. At 10,000 values that is up to 10^8 steps, which is too slow.

## One scan with one allowed change

Walk the list once and count drops, the places where a value is bigger than the one after it. A second drop means `false`, because one change cannot repair two places. At the single drop at index `i`, there are two options:

- Lower `nums[i]`. This works when `nums[i - 1]` is no bigger than `nums[i + 1]`.
- Otherwise raise `nums[i + 1]` to `nums[i]`. This works when `nums[i + 2]` is no smaller than `nums[i]`, since the pair before it is already in order.

Walk through `[2, 3, 3, 2, 4]`. Indexes 0 to 2 are in order, so the first drop is at index 2, where 3 is followed by 2. The value before it, `nums[1]` = 3, is bigger than `nums[3]` = 2, so lowering fails. Raise index 3 to 3. The value after it, `nums[4]` = 4, is no smaller than 3, so the scan continues and finds no second drop. The answer is `true`.

This takes O(n) time and O(1) extra space: one pass with a flag.
