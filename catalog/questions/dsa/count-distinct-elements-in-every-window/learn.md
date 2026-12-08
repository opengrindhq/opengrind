## Pattern

A window of fixed size k that slides one step at a time, with a count kept for each value inside it.

## Key insight

Neighbouring windows share k - 1 values. Going one step means one value leaves on the left and one joins on the right, so each step costs constant work. A value counts toward the answer only while at least one copy is still in the window.

## Questions that lead there

1. Write the answer for the first window. How many values did you look at to get it?
2. Now slide the window one step. Which values are the same as before?
3. Which single value left the window, and which single value joined?
4. If the leaving value still has copies in the window, did the number of distinct values change?
5. So when exactly should the leaving value stop counting?
6. What does that mean for how you store the counts?

## Traps

- **Keeping values whose count fell to zero.** Ask what the number of keys in your map means once a value has left for good. Let them run `drop-zero-trap`.
- **Subtracting from the distinct total on every removal.** Ask whether the value that left still has copies in the window. Let them run `leave-one-copy`.
- **Running the windows to the end of the array.** Ask how many windows there are when the window size is k. Let them run `whole-array`.

## Prerequisites

- Arrays and indexing from zero.
- Hash maps for counting.
- The idea of a fixed-size window over a sequence.
