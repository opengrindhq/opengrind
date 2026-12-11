## Cut chunks off the front

Copy `nums` so the input stays untouched. While the copy is not empty, take its first `size` elements as the next chunk, then keep everything after them as the new copy.

It is correct because each cut takes the next `size` elements in order, and the loop ends exactly when nothing is left. A short last chunk comes out naturally, and an empty array gives no chunks at all.

The cost is in keeping the rest. Each cut copies every element still left. With `size` equal to 1 that is about `n^2 / 2` copies in all. Time `O(n^2 / size)`, space `O(n)`. It is too slow for the largest inputs with small chunks.

## Step a start index

The chunks are fixed by their start positions: `0`, `size`, `2 * size` and so on, while the start is less than the length. A chunk runs from its start up to, but not including, `start + size`, or the length if that is smaller. Copy that range into a new list.

The loop condition does the edge cases for you. If the length is an exact multiple of `size`, the next start equals the length and the loop stops, so there is no empty chunk. If the length is not a multiple, the last start is still inside the array and its chunk ends at the length. An empty array has no start at all, so the answer is an empty list.

Each element is copied exactly once. Time `O(n)`, space `O(n)` for the output.

On the first example, `nums = [4, 8, 15, 16, 23, 42, 7, 11]` and `size = 3`, so the length is 8:

| Start | End (smaller of start + 3 and 8) | Chunk |
|---|---|---|
| 0 | 3 | [4, 8, 15] |
| 3 | 6 | [16, 23, 42] |
| 6 | 8 | [7, 11] |

The next start would be 9, which is not less than 8, so the loop stops. The answer is `[[4, 8, 15], [16, 23, 42], [7, 11]]`.
