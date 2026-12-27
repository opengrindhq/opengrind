## Pattern

Dynamic programming over a few states: group the sequences by last face and run length, and carry one count for each group from roll to roll.

## Key insight

The next roll depends on two facts only: which face came last, and how many times in a row it has just come up. One count for each pair replaces all the sequences.

## Questions that lead there

1. Show `question`. Why is one, three, one allowed, when one, one, three is not?
2. How would you count the sequences with no cleverness at all? How many are there for thirty rolls?
3. Show `next-roll` with the four starts. Which third rolls break a limit after each one?
4. Show the same ending. Why do the first two starts rule out the same face?
5. Show the different run. Both starts end in face two. Why do they rule out different faces?
6. So what must you know about a sequence to say what may come next?
7. How many pairs of last face and run length can there be, with limits up to fifteen?
8. The new roll shows face two. Which sequences could it follow to start a new run? How do you get that number from the total?
9. Which sequences does it make one longer, and which can't take it?
10. Show `roll-table`, then step through it. Before each step, ask what the blue box will hold.
11. Why do the boxes on the right add up to the answer?

## Traps

- **Letting a new run follow the same face.** Ask: "If the last roll was already this face, is this a run of one?" Let them run `example-3`.
- **Throwing away sequences that reach their limit.** Ask: "Can a different face still come next?" Let them run `example-3`.
- **Allowing one repeat too many.** Ask how many boxes a face with a limit of one needs. Let them run `two-rolls-one-face-free`.
- **Updating the table in place.** Ask: "Is this count from before the roll or after it?" Let them run `example-1`.
- **Leaving out the modulo, or letting the subtraction go negative.** Ask which of the two numbers is larger after the remainder is taken. Let them run `twenty-rolls`.

## Prerequisites

- A loop that builds a new table from the previous one.
- Taking a sum modulo a number as you go.
