## Build the whole zigzag list up front

In the constructor, walk the two lists in turn and copy each value into one new list in the order it would come out. Once a list runs out, copy the rest of the other one. Then next returns the copied values in order, and has_next compares the position with the list's length. Correct, with O(n) time to build and O(n) extra space for the copy.

## Stop at the shorter list

Alternate while both lists still have values, and report nothing left as soon as either one is spent. This drops the tail of the longer list. Wrong.

## Turn marker that checks only one list

Keep a turn marker and ask only whether the list it points at still has values. If the turn starts on an empty list, has_next says nothing is left while the other list is full. Wrong.

## Line of lists

Keep a queue of the non-empty lists, each with the position of its next value. next takes the entry at the front, reads its value, and puts the entry back at the end only if its list has more values. has_next checks whether the queue is empty. Each call does a constant amount of work and never copies a value.

Walk through the first example, `[4, 8, 15]` and `[16, 23]`. The queue starts as the first list at position 0, then the second list at position 0. next takes the first list and returns 4, putting it back at position 1. next takes the second list and returns 16, back at position 1. The same pattern gives 8, 23, then 15. After 15 the first list is at its end and is not re-queued, and the second list already left after 23, so the queue is empty.

Each call is O(1) time, and the queue holds at most two entries, so the extra space is O(1).
