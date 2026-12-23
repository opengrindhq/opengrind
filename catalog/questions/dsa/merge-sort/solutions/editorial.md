## Insertion sort

A small value can sit at the very end of the list, far from its place. Something has to carry it to the front.

The simplest way is to place the values one at a time. Keep the front of the list in order. Take the next value and slide it left past every larger one. This is insertion sort.

The picture below runs it on the first example. Watch the blue cells: each is a value that had to move one place right to make room.

<figure data-figure="insertion"></figure>

It is correct, because the front stays in order after every step. But a value may have to pass every value before it. For 50,000 values in falling order, that is about 1.25 billion moves.

That is O(n²) time. It needs O(1) space beyond the list it returns. It is also not merge sort, which is what the question asks for. We need a way to carry a value far in a few moves.

## Merge sort, top down

Suppose the left half and the right half are each sorted already. Then the smallest value of all is at the front of one of them. So one comparison finds it.

Take that value out, and the same is true of what is left. Keep taking the smaller front value until one half is empty. This is a merge, and it takes one pass.

The picture below runs the last merge of the first example. Watch the two fronts: the smaller goes out. When one half is empty, the orange values are copied over with no comparison.

<figure data-figure="one-merge"></figure>

### Where the sorted halves come from

They come from the same method, used on a shorter list. Split each half again, until a part holds a single value. One value alone is already sorted, so there the splitting stops. Then the parts are merged on the way back up. Solving a problem by splitting it and combining the answers is called divide and conquer.

The picture below shows the whole sort as a tree of calls. Each box is a call with its part of the list, and its sorted answer appears on the line above it. Watch the answers climb: a call can merge only when both lines below it have one.

<figure data-figure="whole-sort"></figure>

### Why it's correct

Single values are sorted. Each merge takes two sorted halves and always sends out the smallest value left. So its result is sorted too, all the way up to the full list.

The trap is the leftovers. When one half is empty, the other still holds values, and they must be copied. Either half can be the one that empties first. Code that copies only the left half's leftovers returns `[1]` for `nums = [1, 2]`.

Another slip is to end each half with a large marker, so that no half looks empty. The marker must be larger than every value allowed. With a marker of 10,000, `nums = [20000, 1]` returns `[1, 10000]`.

When the fronts are equal, either order gives the right answer here. Taking the left one first keeps equal items in their original order, which matters when you sort records. A sort that does this is called stable.

### Cost

Each level of the tree halves the length of the parts, so there are about log₂ n levels: 16 for 50,000 values. The merges on one level copy each value at most once. That is O(n log n) time.

The merged values need a second place to go while the halves are still being read. That is O(n) space. The calls waiting on each other add only O(log n).

The Python code makes new lists for the halves. The other three sort ranges of one list and share one buffer. The comparisons are the same.
