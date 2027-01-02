## Pattern

Build a lookup once, then answer many questions from it. Here the values are 1 to `n`, so a plain list indexed by value is enough.

## Key insight

`b` goes from a position to a value, and the question needs a value's position. One pass over `b` can store that the other way round, and then every answer is one read.

## Questions that lead there

1. Show `question`. Where is the first value of `a` in `b`? What should the answer list start with?
2. How would you find the position of one value with no cleverness at all? Show `scan`, then step through it.
3. How many comparisons does the scan for a value at position 3 take? So how many for the whole list?
4. Could a luckier order of `a` or `b` make that total smaller?
5. What did the first scan read that a later scan had to read again?
6. `b` tells you the value at a position. What would you like to have instead?
7. The values are exactly 1 to `n`. What does that let you use a value for? Show `fill`, then step through it.
8. Why is no slot written twice, and why is none from 1 to `n` left empty?
9. Now how do you answer for one value of `a`? Show `read`, then step through it.
10. What do you pay for the speed?

## Traps

- **Filling the list from a.** Every value then finds its own place in a, so the answer is always 1, 2, 3 and so on. Ask: "Which list are the positions in?" Let them run `shuffled-small`.
- **Returning positions counted from 0.** Ask what the first position in b is called. Let them run `example-1`.
- **Making only n slots.** The largest value has nowhere to go. Let them run `single-house`: Python and Java fail there, while C++ and JavaScript may not notice.
- **Reading the slots in order instead of by a's values.** That returns the positions of 1, 2, 3 and so on, and never uses a. Let them run `shuffled-small`.

## Prerequisites

- Lists, and the difference between an index and the value stored there.
- Why a loop inside a loop can be slow on a long list.
