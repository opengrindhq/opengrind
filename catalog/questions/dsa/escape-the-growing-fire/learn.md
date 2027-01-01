## Pattern

Binary search on the answer, where each guess is checked by a breadth-first search against fire times worked out once.

## Key insight

A longer wait makes you later at every cell, and the fire's times never change. So once one wait fails, every longer wait fails too. The waits that work all come before the ones that don't, and one walk says which side a guess is on.

## Questions that lead there

1. Show `question`. Say the rules back: what moves first in a minute, you or the fire?
2. Does anything you do change the fire? So what can you work out before you move?
3. How would you find the minute the fire reaches each cell? Show `fire-times`, then step through it.
4. What does the number in the start cell tell you about the wait?
5. Now fix a wait. Which two numbers do you compare before you enter a cell?
6. Could reaching a cell later ever help you? What does the fire do in the meantime?
7. How would you find the longest wait with no cleverness? Show `each-wait`, then step through it.
8. At a wait of 2, which cells stop you, and why?
9. What if the fire can never reach you? How many walks is that on 20,000 cells?
10. If a wait of 3 fails, what do you know about 4? If 1 works, what about 0?
11. So which wait should you try first? Show `halve-waits`, then step through it.
12. Why is `m * n` a wait that fails, once you know that waiting forever fails?
13. What if you and the fire reach the safehouse in the same minute? Show `same-minute`, then step through it.

## Traps

- **Wanting to be strictly first at the safehouse.** Ask who steps in first when the two minutes are equal. Let them run `trap-exact-arrival`.
- **Allowing a tie at every cell.** Ask what happens if the fire enters a grass cell just after you do. Let them run `no-wait-walls`.
- **Leaving out the check for waiting forever.** Ask what the search returns when there is no fire. Let them run `example-3`.
- **Forgetting that the fire spreads as you walk.** Ask whether a cell that is open now is still open when you get there. Let them run `fire-next-door`.
- **Trying every wait.** It gives the right answers but is too slow. Let them run `max-size-sealed-fire`.

## Prerequisites

- Breadth-first search on a grid, from one cell and from several at once.
- Binary search on a range where the answer changes from yes to no once.
