## Pattern

Greedy reach: keep the last day you can pay, and make each new piece as large as it can be without leaving a gap.

## Key insight

If the pieces pay every day up to `top`, the next piece can be at most `top + 1` shares. That size takes the reach to `2 × top + 1`, so the sizes double: 1, 2, 4, 8.

## Questions that lead there

1. Show `question`. What must the worker hold at the end of day 1? What sizes of piece can do that?
2. On day 2, you could hand over another single share. What else could you do, since the worker can give pieces back?
3. With pieces of 1 and 2 shares, which days can you pay?
4. Day 4 needs one more piece. What is the largest it can be, and why not larger? Show `day-by-day`, then step through it.
5. Look at the grid once it is full. On which days was a new piece made? What did the days between them tell us?
6. If the pieces pay days 1 to `top`, how far do they reach with one more piece of `top + 1`?
7. Show `reach`, then step through it. Why is the last piece 3 and not 8?
8. Four pieces came out. How many cuts is that?
9. Could three pieces ever pay 10 days? How many different totals can three pieces make?

## Traps

- **Counting cuts as if they were pieces.** Ask: "How many pieces does one cut leave?" Let them run `three-days`.
- **Returning the number of pieces.** The last piece is what remains, so it needs no cut. Let them run `example-1`.
- **Counting the empty payment as a day.** Three pieces can be handed over in 8 ways, but one way is to hand over nothing. So they pay 7 days, not 8. Let them run `eight-days`.
- **One cut for every day.** Ask what the worker could give back. Let them run `four-days`.

## Prerequisites

- A loop that runs until a number reaches a limit.
- Why doubling reaches a large number in few steps.
