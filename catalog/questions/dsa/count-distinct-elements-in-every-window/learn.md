## Pattern

A sliding window of fixed size, with a count kept for each value inside it. Each move updates the counts from the value that leaves and the value that joins.

## Key insight

Neighbouring windows share all but two values. So one move changes at most two entries in the counts, and the number of entries is the number of distinct values. An entry lasts exactly as long as a copy of its value is inside.

## Questions that lead there

1. Show `question`. What is the answer for the first window, and which value did you count only once?
2. How would you answer every window with no cleverness at all? Show `every-window`, then step through it.
3. What do the orange cells say about the work?
4. Go from one window to the next. Which value leaves, and which value joins?
5. What could you keep about the first window, so that you never read all of it again?
6. The first window holds two copies of 1. What would you write down for 1, and why is a plain list of values not enough?
7. Now a 1 leaves, but another 1 is still inside. Is there one distinct value fewer?
8. So when exactly should a value stop counting? Show `next-windows`, then step through it.
9. What goes wrong if an entry stays when its count reaches 0? Show `stale-entry`, then step through it.
10. What goes wrong if every value that leaves takes one off the answer? Show `always-minus`, then step through it.
11. How many times does each value join, and how many times can it leave? What does that make the cost?

## Traps

- **Keeping an entry at 0.** Ask what the number of entries means once a value's last copy has left. Let them run `drop-zero-trap`.
- **Taking one off for every value that leaves.** Ask whether another copy is still inside. Let them run `leave-one-copy`.
- **Keeping a set in place of counts.** A set can't say that a second copy is inside, so one copy leaving wipes out both. Let them run `leave-one-copy`.
- **Starting a window at every position.** Ask how many windows there are when k is the size of the array. Let them run `whole-array`.

## Prerequisites

- Arrays, and positions that start from 0.
- Counting with a hash map, and removing an entry when its count reaches 0.
