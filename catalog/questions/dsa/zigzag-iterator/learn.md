## Pattern

Take values from several lists in turn, when each list can run out at a different time. Keep a queue of the lists that still have values.

## Key insight

The front list gives a value, then goes to the back of the line if it has more. A list with nothing left doesn't rejoin. So whoever is at the front always has a value, and an empty line means nothing is left.

## Questions that lead there

1. Show `question`. Which value comes out first, and which list gives the one after it?
2. The second list runs out before the first. Where does the last value come from?
3. What is the plainest way to be sure of the order? Show `copy-all`, then step through it.
4. What did the constructor do that the caller may never need? What is now stored twice?
5. To answer one `next`, do you need the whole order? What is the least you need to know?
6. A list has just given a value and has more. Where should it stand to wait for its next turn? What if it has nothing left?
7. What must an entry in the line remember, besides which list it is?
8. Show `take-turns`, then step through it. Stop after 40. Why does list 0 not go to the back?
9. List 1 is now alone. What changes in the code for it?
10. What is the only thing `has_next` has to check, and why is that enough?
11. What should the constructor do with an empty list? Show `empty-start`, then step through it.
12. What if `has_next` asked only the list whose turn it is? Show `turn-only-trap`, then step through it. What should the last call say?
13. What does one call cost, and how many entries can the line hold?

## Traps

- **Asking only the list whose turn it is.** Ask who still has a value when that list has none. Let them run `turn-on-spent-list`, and `edge-empty-first-short` for the same mistake on the first call.
- **Stopping when either list runs out.** Ask who gives the values still left in the longer list. Let them run `edge-first-longer`.
- **Letting an empty list join the line.** Ask what the next read would find when that list reaches the front. Let them run `example-2`.
- **A check that uses up a value.** Ask what two checks in a row should say. Let them run `edge-has-next-twice`.

## Prerequisites

- Queues: join at the back, leave from the front.
- Reading a list by position.
- Writing a class that remembers its state between calls.
