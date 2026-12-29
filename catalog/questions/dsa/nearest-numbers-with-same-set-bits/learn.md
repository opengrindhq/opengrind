## Pattern

Bit manipulation: move one 1 by one step, then pack the 1s below it.

## Key insight

The highest place that changes decides how far the number moves, so change the lowest place that can work. For the next number, that is the lowest 0 with a 1 on its right: it becomes 1, and the 1s left below it drop to the right end. For the previous number, it is the lowest 1 with an empty place on its right: it moves down, and the 1s below it are packed right under its old place.

## Questions that lead there

1. Show `question`. Why isn't 11 the answer above 10?
2. How would you find both numbers with no cleverness? How far might you have to count when the only 1s of n are its top two bits?
3. A larger number needs some 0 turned into a 1. Why must that 0 have a 1 on its right?
4. Which of those 0s raises n the least? Show `move-up` up to the crossed-out zeros, then go on to the moved 1.
5. Is 44 the nearest number above 28? What can you do with the two 1s that are left? Show the last stage.
6. What does adding the lowest 1 of n do to the 1s next to it? Show `carry`, then step through it.
7. After the addition, how many 1s are missing, and where can we get them from?
8. Now go down. Which 1 can move right, and which can't? Show `move-down`, then step through it.
9. What does it mean if no 1 has room?
10. What goes wrong if only one 1 moves? Show `one-swap`, then step through it.

## Traps

- **Leaving the lower 1s behind when going down.** Ask whether the other 1s could sit higher. Let them run `trap-nine`.
- **Leaving the lower 1s in place when going up.** Ask whether the other 1s could sit lower. Let them run `typical-twenty-eight`.
- **Moving the highest 1 down.** It drops the number much too far. Ask which 1 costs the least to move. Let them run `alternating-bits`.
- **Moving a 1 that has no room.** When every place on its right is full, the count changes. Let them run `three-all-ones`.
- **Counting one number at a time.** It is right, but one input can take 400 million steps, which is too slow in Python. Let them run `two-top-bits`.

## Prerequisites

- Binary numbers, and what a 1 at each place is worth.
- Bitwise AND, OR and XOR, and shifting left and right.
- Carrying in binary addition.
