## Try each speed from 1 upward

Start at speed 1. For each speed, count the hours it takes to clear every heap: a heap of p fruits takes ceil(p / speed) hours. Stop at the first speed whose total fits within h. This is correct, and simple. But the answer can be as large as the biggest heap, and each speed costs a full pass over the heaps: O(n × max(piles)) time, O(1) space. With 10,000 heaps of up to a billion fruits, that is far too many passes.

## Binary search the speed

The hours needed fall as the speed rises, so the speeds that work form a block: every speed from the answer up works, and every speed below it fails. The answer is the first speed in that block, which a binary search finds.

Set the range from 1 to the largest heap. The largest heap is always enough, because each heap then takes one hour, and h is at least the number of heaps. At each step, test the middle speed. If it fits, the answer is that speed or lower, so keep the lower half. If it does not fit, the answer is above it, so keep the upper half.

Take the first example, `piles = [5, 9]` with `h = 6`. The range starts at 1 to 9.

| Low | High | Middle | Hours at middle | Fits in 6? | New range |
|---|---|---|---|---|---|
| 1 | 9 | 5 | 1 + 2 = 3 | yes | 1 to 5 |
| 1 | 5 | 3 | 2 + 3 = 5 | yes | 1 to 3 |
| 1 | 3 | 2 | 3 + 5 = 8 | no | 3 to 3 |

The range has closed on 3, which is the answer.

Each test costs one pass over the heaps, and there are about log(max(piles)) tests. The total is O(n log(max(piles))) time and O(1) extra space.
