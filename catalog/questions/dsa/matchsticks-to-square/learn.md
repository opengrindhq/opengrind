## Pattern

Dynamic programming over subsets: one bit per stick, and one yes or no for each group of sticks.

## Key insight

Finish one side before starting the next. What the current side holds is the total laid so far, modulo the side length. So it depends only on which sticks are used, not on their order, and each group is decided once.

## Questions that lead there

1. Show `question`. How long must each side be? When can you say no straight away?
2. A stick fits on two sides. Which one would you choose? Show `shortest-first`, then step through it. Which stick was the mistake, and when did it show?
3. How would you be sure to find a square if there is one? How many ways is that for 15 sticks?
4. Show `line-up` one part at a time. When is a side finished? What does the current side hold?
5. If the same sticks were laid in another order, what would the current side hold?
6. So how many different situations are there for 15 sticks?
7. Show `groups`, then step through it. Before each step, ask which sticks fit next, and which boxes that marks.
8. Two orders lead to one box. What work does that save?
9. Why is every box settled by the time we get to it?
10. No box with the 6 is ever marked. Why? What does that say about the answer?

## Traps

- **Always using the shortest side.** Ask whether a stick could be the exact fit for a longer side. Let them run `greedy-trap`.
- **Trusting the total.** Ask whether a total that divides by four, with no stick too long, always makes a square. Let them run `five-equal-trap`.
- **Leaving out the room check.** Ask what happens if a stick crosses the end of a side. Let them run `five-equal-trap` again: every group would be marked, and the answer would be a wrong yes.
- **Forgetting to take the total modulo the side.** Then the room never opens again after the first side is full. Let them run `example-1`, which would come out as a wrong no.
- **Skipping the check that the total divides by four.** A side rounded down can still let every stick be laid. Let them run `eight-with-long-one`.

## Prerequisites

- Recursion that undoes a choice when it fails.
- Bitmasks: a set of up to 15 items stored in one integer.
- Remainders: what is left after dividing by the side length.
