## Pattern

Dynamic programming over where the two fingers rest, filled from the last letter back.

## Key insight

What the rest of the word costs depends only on where the two fingers rest now. One of them is always on the letter just typed, so there are few places to remember.

## Questions that lead there

1. Show `question`. One finger types F. Which finger would you use for I, and why?
2. What does S cost after that choice? Would the other choice have been cheaper in the end?
3. If the closest finger isn't always right, what do you have to try at every letter?
4. Show `choices` and step through it. In each box, what does each finger's move add to the box under it?
5. Two boxes have fingers on S and I. Does it matter how the fingers got there? What does that suggest?
6. How many places can one finger rest, counting not being on a key yet? So how many pairs are there?
7. After the last letter, what is left to pay? Which row can you fill next?
8. Show `table` and step through it. Which two numbers does the blue pair add, and which two does the orange pair add?
9. When the other finger moves, which finger is left waiting, and where?
10. Which rows do you still need once a new row is filled?

## Traps

- **Always using the closest finger.** A free finger spent early may be needed later. Let them run `example-4`: it gives 7, not 5.
- **Making the fingers take turns.** One finger may type several letters in a row. Let them run `zab-trap`: it gives 4, not 1.
- **Starting the fingers on the first two letters.** The second finger can wait until it is worth using. Let them run `abz-trap`: it gives 4, not 1.
- **Losing the finger left behind.** When the other finger moves, the waiting one is on the letter just typed. Mixing them up gives 0 on `zab-trap`.
- **Charging for a first press.** Treating a free finger as if it rested on A gives 1 on `two-letters`, not 0.

## Prerequisites

- Recursion that tries every choice.
- Filling a table where each entry reads earlier ones.
- Distance on a grid as rows plus columns.
