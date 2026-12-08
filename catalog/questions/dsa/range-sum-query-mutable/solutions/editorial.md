## Add up the range on every query

Keep the array as it is. An update changes one value. A sum adds the values from `left` through `right`. Each sum takes O(n) time and each update O(1). That is correct, and with the limits it is fast enough for short arrays, but with 30,000 values and 30,000 calls the sums alone can reach hundreds of millions of additions. Too slow.

## Keep running totals and rebuild them after each update

Store the running total at each position. A sum from `left` to `right` is the total at `right` minus the total just before `left`. Queries take constant time. An update changes every later total, so the totals are rebuilt: O(n) per update, O(1) per sum. This is fine when updates are rare, and too slow when they are many.

## Use a binary indexed tree

Each index `i` stores the sum of the block of values that ends at `i` and has length `i & -i`, the lowest set bit of `i`. Any prefix of the array adds up about log n blocks: drop the lowest set bit each step. An update changes the value at one index, so it adds the change to the blocks that contain it: again about log n of them. Both operations take O(log n) time, and the tree uses O(n) space.

On `[2, 4, 6]`, in one-based indexing the stored blocks are 2 at position 1 (length 1), 6 at position 2 (length 2, values 2 and 4) and 6 at position 3 (length 1). The sum from index 0 to 1 is the prefix through position 2 minus the prefix before position 1: 6 - 0 = 6. Now `update(2, 5)` changes the value by 5 - 6 = -1, so position 3 becomes 5; position 4 does not exist, so the update stops. The sum from 0 to 2 is the prefix through position 3: block 3 (5) plus block 2 (6), which is 11.
