## Close a block when the next number is not next

The list is sorted and the values are distinct, so a block is a stretch where each number is exactly one more than the one before. A block ends at the last number before a break, and a break is any place where the next number is not one more.

Walk the list once. Keep the position where the open block started. At each number, look at the next one. If the next number is not exactly one more, the block ends here: write it out, then start a new block at the next position.

Take `nums = [-3, -2, 0, 10, 11, 12]`:

| Index | Number | Next number | Break? | Written |
|---|---|---|---|---|
| 0 | -3 | -2 | no, keep going | |
| 1 | -2 | 0 | yes | `-3->-2` |
| 2 | 0 | 10 | yes | `0` |
| 3 | 10 | 11 | no, keep going | |
| 4 | 11 | 12 | no, keep going | |
| 5 | 12 | none | end of list | `10->12` |

A block of one number is written as that number. A longer block is written as its first and last number with `->` between them.

The loop looks at each number once, so the time is O(n). The output holds one string per block, so the space is O(n). Two neighbours at opposite ends of the 32-bit range are further apart than a 32-bit integer can hold, so subtracting them there would wrap. The C++ and Java solutions compare in 64 bits to be safe.
