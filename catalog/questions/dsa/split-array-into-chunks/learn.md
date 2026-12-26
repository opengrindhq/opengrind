## Pattern

One pass over an array, moving a start position a fixed distance each time and copying one chunk from it.

## Key insight

Every chunk before the last is full, so the starts are known in advance: `0`, `size`, `2 * size` and so on, while the start is less than the length. A chunk ends at its start plus `size`, or at the length if that comes first. So each element is copied once, only the last chunk can be short, and no chunk is empty.

## Questions that lead there

1. Show `question`. Cut this array by hand. What is in each chunk?
2. What is the plainest way to do it in code, taking chunks off the front?
3. Show `front`, then step through it. What does the orange row cost? How many copies is that for 100,000 elements and a size of 1?
4. Where does each chunk start in the array? How far apart are the starts?
5. If you know the start, do you still need to keep the rest?
6. Where does a chunk end? When would that end be past the array?
7. Show `starts`, then step through it. Can an element be skipped, or taken twice? Why not?
8. When should the loop stop? What does that give for an empty array?
9. What if you count the chunks first, by dividing and rounding down? Show `dropped`, then step through it.
10. What if you always add one more chunk? Show `extra`, then step through it.

## Traps

- **Counting only the full chunks.** Dividing and rounding down loses a short last chunk. Ask where the elements after the last full chunk go. Let them run `short-tail-trap`, then `size-above-length`.
- **Always adding one more chunk.** That makes an empty chunk when the length divides evenly. Ask how many chunks there are when nothing is left over. Let them run `exact-multiple-trap`.
- **One empty chunk for an empty array.** The answer is an empty list. Ask which starts are less than a length of 0. Let them run `empty`.
- **Copying the rest every time.** Each cut copies everything still left. Ask how much work that is when the size is 1. Let them run `size-one-row` in Python or JavaScript, where it runs far past the time limit. C++ may still pass, so go by the number of copies.

## Prerequisites

- Arrays, and positions that start at 0.
- Copying part of an array from a start up to, but not including, an end.
- Counting how many copies a loop makes.
