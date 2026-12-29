## Pattern

Dynamic programming with a bitmask as the state: one count for each possible top row, worked out height by height.

## Key insight

A new row touches only the row right under it. So a wall can be summed up by its top row, and a row by the places of its joints.

## Questions that lead there

1. Show `question`. Why is the second wall not sturdy? Do the ends of the rows count?
2. A row 8 wide can be filled in up to 128 ways. How many stacks is that for 100 rows? Can we build them all?
3. Forget the wall. How would you list every way to fill one row?
4. What do you need to remember about a row to know if it clashes with another?
5. How could one number hold that? Show `one-row`, then step through it. Ask why the number doesn't change when the row is full.
6. How do you test two of those numbers for a clash? Show `which-fit`, then step through it. Before each step, ask which rows will turn orange.
7. You have a sturdy wall and lay one more row on it. Which of the rows below can it clash with?
8. So which walls can share one count?
9. Show `row-on-row`, then step through it. At three rows high, ask where each number in the sum comes from.
10. Which counts do you add up at the end, and how much work is one more row?

## Traps

- **Clashing only when all the joints match.** One shared joint is enough. Ask: "Do 1+1+2 and 2+2 line up anywhere?" Let them run `joint-overlap-trap`: this gives 80, and the answer is 2.
- **Counting the right end as a joint.** Then every row clashes with every other. Let them run `example-3`: this gives 0, and the answer is 1.
- **Never letting a row lie on itself.** A row with no joints can. Let them run `full-width-brick`: with that rule it gives 0, and the answer is 1.
- **Adding one height too many.** The starting counts are already a wall one row high. Let them run `example-2`: one extra round gives 9, and the answer is 4.
- **Treating 2+3 and 3+2 as the same row.** The order of the bricks decides where the joints are. Let them run `two-bricks-one-row`: without the order it gives 1, and the answer is 2.
- **Leaving out the modulo.** Let them run `seven-high-all-bricks`: the full count is over 52 billion.

## Prerequisites

- Recursion that tries every choice.
- Setting a bit with a shift, and testing shared bits with and.
- Building one column of answers from the column before.
