## Pattern

A stack that keeps one extra fact beside each value, here the smallest value so far, so a question about the whole stack is answered from its top.

## Key insight

A pop leaves exactly the values that were there before the popped one was pushed, and their minimum was known then. So keep it: beside each value, store the smallest value at or below it. Push needs one comparison, pop removes both entries, and the old minimum is on top again.

## Questions that lead there

1. Show `question`. Which of these calls does a plain stack already answer at once, and which one doesn't it?
2. What is the plainest way to answer `get_min`? Show `scan`, then step to the first `get_min`. How many values did it look at?
3. Step to the next `get_min`. Which of those values had it seen already?
4. What if you save the smallest value in one variable? Show `one-minimum`, then step through the pushes. When does the variable change?
5. Step to the first `pop`. What should the minimum be now, and where did that number go?
6. After a pop, which values are left? When was the stack exactly like that before, and what was its minimum then?
7. So what could you store with each value, so that a pop never has to look for anything? Show `pairs`, then step through the pushes.
8. At `push(5)`, why does `mins` get another 2? Why is comparing with the top of `mins` enough?
9. Step to the pops. Which entry comes to the top of `mins` each time, and why is it right?
10. What happens when two copies of the smallest value are on the stack, and one leaves?
11. What do the four calls cost now, and how much extra space do they need?

## Traps

- **One variable for the minimum.** Ask: "After you pop the smallest value, where is the new smallest?" Let them run `min-goes-away`.
- **Copies of the minimum.** Skipping an entry for an equal value loses the minimum too early. Ask: "If one -1 leaves, is the minimum still -1?" Let them run `copies-of-minimum`.
- **Pushing onto an empty stack.** There is no minimum yet to compare with. Let them run `empty-then-refill`.
- **Popping only one stack.** The two stacks must always have the same height. Let them run `descending-then-climb`.

## Prerequisites

- A stack: the last value pushed is the first one popped.
- Writing a class with several methods that share its fields.
- What O(1) per call means.
