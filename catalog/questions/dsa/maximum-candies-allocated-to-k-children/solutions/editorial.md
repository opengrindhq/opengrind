## Try every size from the largest pile down

Start with the largest pile as the size, and count how many children the piles can feed at that size: each pile gives `pile // size` shares. The first size that feeds `k` children is the answer. If none does, the answer is 0. The loop can run as far as the largest pile, and each step looks at every pile: O(C × n) time, where C is the largest pile, and O(1) space. With a pile of ten million, this is far too slow.

## Binary search on the size

If a size feeds `k` children, every smaller size does too, since each pile splits into at least as many shares. So the sizes that work form a run that starts at 1, and the answer is where that run ends. Binary search finds that end.

Take `candies = [4, 7, 10]` and `k = 5`. The range starts as `lo = 0`, `hi = 10`.

| Low | High | Middle | Shares at that size | Result |
|---|---|---|---|---|
| 0 | 10 | 5 | 0 + 1 + 2 = 3 | too few, high becomes 4 |
| 0 | 4 | 2 | 2 + 3 + 5 = 10 | enough, low becomes 2 |
| 2 | 4 | 3 | 1 + 2 + 3 = 6 | enough, low becomes 3 |
| 3 | 4 | 4 | 1 + 1 + 2 = 4 | too few, high becomes 3 |

The range is now a single size, 3, which is the answer.

Each check adds up n piles, and the range halves each time, so the time is O(n log C). The space is O(1).
