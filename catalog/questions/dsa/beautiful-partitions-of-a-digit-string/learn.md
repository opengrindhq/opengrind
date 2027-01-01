## Pattern

Count the splits piece by piece with dynamic programming, and use prefix sums so each count is one read.

## Key insight

Once the last piece is chosen, only the number of ways to split the digits before it matters. The allowed starts for a piece only grow as its end moves right, so one running total holds their sum.

## Questions that lead there

1. Show `question`. What makes each of the two pieces beautiful?
2. Could you try every split? Roughly how fast does the number of splits grow?
3. Look only at the last piece. If it starts after 4 digits, what is left to count?
4. What should one box hold, so that a later piece can use it?
5. For a piece that ends after 8 digits, which digit does it close on? Which starts are far enough back?
6. Show `adding`, then step through it. Why does box 3 add nothing in the last row, though it holds one way?
7. What does each box cost, with 1,000 digits?
8. When the end moves one digit right, which starts are new, and which did we already add?
9. What could you keep, to avoid adding those again? Show `running`, then step through it.
10. Why is the blue total always to the left of the orange boxes?

## Traps

- **Dropping the start that is exactly far enough.** A piece of exactly the least length is allowed. Let them run `pair-whole-piece`.
- **Reading the total too far right.** That lets in a piece that is too short. Let them run `last-piece-too-short`.
- **Checking only how a piece opens, or only how it closes.** Let them run `prime-ends-only` without the closing rule, and `nine-start` without the opening rule.
- **Adding 1 for each start.** A start brings every way to split the digits before it. Let them run `many-cuts`.
- **Keeping the counts from earlier rounds.** The question wants exactly k pieces. Let them run `pair-two-pieces`.

## Prerequisites

- Filling a table where each row comes from the row before.
- A running total over a list.
- Adding modulo a large number.
