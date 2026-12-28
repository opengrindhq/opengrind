## Pattern

Counting walks with recursion that remembers. The answer from a situation depends only on where Alice is and what she may do next.

## Key insight

From above stair `k + 1`, Alice can never get back to `k`, so the walk can stop there. Below that, her stair, her next jump and whether she just stepped down decide everything, so each such situation needs counting only once.

## Questions that lead there

1. Show `question`. Which two moves can Alice make from stair 1? What changes after a jump?
2. The staircase never ends. When could you stop following her?
3. Show `too-high` up to one stair above k. Can she still reach k from there?
4. Now show two stairs above k. What must she do after stepping down? Where does that leave her? Then show the last stage.
5. When she stands on k, is she finished? How could she come back to it?
6. From any stair, how would you add up the ways to reach k? Which three parts does the sum have?
7. Show `walk` and step through it. At each step, what does the jump give, what does the step down give, and does stopping here count?
8. Two boxes for stair 3 are orange. What is the same about them? Why is it safe to use the first one's count again?
9. There are also two boxes for stair 1 that come just before a jump of 2, and their counts differ. What could Alice do in one that she couldn't in the other?
10. For a huge k, how many jumps fit before she is too high? How many stairs are possible after each number of jumps?

## Traps

- **Stopping at the first arrival.** She can go on and come back, and that is another way. Let them run `two-stairs`: it gives 3, not 4.
- **Cutting off everything above k.** One stair above is still one step from k. Let them run `example-2`: it gives 2, not 3.
- **Forgetting the last move in what is stored.** Two situations on the same stair then share one count. Let them run `stair-one`: it gives 3, not 4.
- **Allowing two steps down in a row.** Let them run `nine-stairs`: it finds ways where there are none.
- **Leaving out the way with no moves.** When k is 1, Alice is already there. Let them run `stair-one` and ask for the shortest way.

## Prerequisites

- Recursion with more than one argument.
- Storing the answer of a call and reading it back.
- Powers of two, and why few of them fit below a large number.
