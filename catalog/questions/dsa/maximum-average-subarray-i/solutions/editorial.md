## Add up every block

Try every starting place. For each one, add up the k numbers from there. Keep the largest total, and divide it by k at the end. This is correct and easy to check by hand.

It is slow, though. With n numbers and blocks of length k there are about n blocks, and each one costs k additions, so the time is O(n × k). Neighbouring blocks share k - 1 numbers, and this method adds them again each time.

## Slide one block along with a running total

Start with the first block and find its total. When the block moves one place to the right, only two numbers change. The number on the right enters, and the number on the left leaves. So the new total is the old total, plus the entering number, minus the leaving one.

Keep the largest total seen as the block moves along the list. At the end, divide it by k.

Here is the walk through `nums = [4, -2, 6, 1, 5]` with `k = 2`:

| Block | Numbers | Total | Best so far |
|---|---|---|---|
| 1 | 4, -2 | 2 | 2 |
| 2 | -2, 6 | 4 | 4 |
| 3 | 6, 1 | 7 | 7 |
| 4 | 1, 5 | 6 | 7 |

The best total is 7, so the answer is 7 / 2 = 3.5.

The list is read once, with constant work at each step. The time is O(n), and the extra space is O(1).
