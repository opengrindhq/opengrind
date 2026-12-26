## Pattern

A single pass that remembers one yes-or-no fact about what it has already read.

## Key insight

The string starts with a 1, so the first segment is always there, and a 0 ends it. Any 1 after a 0 is in a second segment. So all we need to remember is whether a 0 has gone by.

## Questions that lead there

1. Show `question`. How many segments of ones are here? What splits them?
2. How would you do it with no cleverness at all? What would you write down for each segment?
3. Do you need that list, if the answer is only true or false?
4. We are in the first segment and read a 0. Can a later 1 still belong to that segment?
5. So when you read a 1, what do you need to know about the characters before it?
6. Show `split`, then step through it. Why can we stop at the third box?
7. We have read a 0. Why not return false right away? Show `one-segment`, then step through it.
8. If there is a second segment, could this pass ever miss it?
9. Would counting the 0s do? Show `count-zeros`, then step through it.
10. What about looking for two 0s together? Show `double-zero`, then step through it.

## Traps

- **Counting the 0s.** Ask: "Can a single 0 split the 1s?" Let them run `single-zero-split`.
- **Looking for two 0s together.** Ask: "Do the 0s have to touch to split the 1s?" Let them run `alternating-trap`.
- **Returning false at the first 0.** Ask: "What if nothing but 0s comes after it?" Let them run `one-zero`.

## Prerequisites

- Looping over a string one character at a time.
- A variable that is true or false, and returning from inside a loop.
