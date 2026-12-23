## Pattern

Splitting a list into three groups in one pass, by growing a finished zone at each end around a middle that shrinks. It is called three-way partitioning.

## Key insight

One look at a value says which zone it belongs to. Swap a 0 to the front zone, pass over a 1, swap a 2 to the back zone. After a swap with the back, the value that came in has not been looked at, so the scan stays on it.

## Questions that lead there

1. Show `question`. If you could only find the smallest value in a list, how would you use that to put this list in order?
2. Show `each-spot`, then step through it. How many looks does it take, and how many of them tell you something new?
3. There are only three values. What do you need to know about the list to write the answer from nothing?
4. Show `rewrite`, then step through it. Why is it safe to write over the old values?
5. That goes through the list twice. When you look at a value for the first time, what do you already know about where it goes?
6. Say you keep the finished 0s at the front and the finished 2s at the back. Which positions do you have to remember?
7. Show `three-zones` at its start. What is true of the values before low, from low up to mid, from mid to high, and after high?
8. Step through it. After a 0 is swapped to the front, what value came back, and has it been looked at?
9. After a 2 is swapped to the back, has the value that came in been looked at? So what should mid do? If they would move it on, show `skipped-check` and step through it.
10. When is there nothing left to look at?

## Traps

- **Moving the scan after a swap with the back.** Ask whether anyone has looked at the value that came in. Let them run `swapped-in-zero`.
- **Stopping one value early.** When mid and high are the same position, ask whether that value has been looked at. Let them run `last-slot-unchecked`.
- **Keeping mid still after a swap with the front.** At the start low and mid are the same position. If only low moves on, mid falls behind it. Ask what came back from the front. Let them run `example-2`.

## Prerequisites

- Swapping two values in a list.
- Saying what is true before and after each pass of a loop.
