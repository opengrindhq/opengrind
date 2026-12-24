## Pattern

A two-player game searched with minimax, where each set of numbers gone is one position, kept as a bitmask and answered once.

## Key insight

A pick wins if it reaches the target, or if it leaves the other player in a position they can't win. The numbers gone decide both the total and what is left, so every order of the same picks shares one answer.

## Questions that lead there

1. Show `question`. The first player picks 4. What does the second player do?
2. So how do you judge a pick, if not by its size?
3. When is a pick a win at once? When is it a win although the target isn't reached yet?
4. If every pick leads to a position the other player can win, what do you say about the player to move?
5. Show `every-reply`, then step through it. Why is one green box under a box not enough to make it red?
6. In that picture, which two boxes ask the same question? What is the same about them?
7. Does the running total depend on the order of the picks?
8. How could you write down which numbers are gone, as one number? Show `one-number`, one row at a time.
9. The pool adds up to 10 and the target is 9. Does the first player win? Show `remember`, then step through it.
10. Which boxes in it are blue, and what was saved by not searching after them?
11. How many sets can a pool of 20 numbers have? How much work is each?
12. What does the search say when the pool runs out before the target is reached? Is that right?

## Traps

- **Adding up the pool.** Ask whether the second player gets a turn. Let them run `sum-trap`.
- **Always taking the largest number.** Ask what the other player does after that. Let them run `greedy-trap`.
- **Looking only at the first pick.** Ask whether the game can last more than one turn. Let them run `single-move-trap`.
- **Keeping answers under the running total.** Ask: "Can two different sets of picks add up to the same total? Do they leave the same numbers?" Let them run `sum-trap`.
- **Not checking that the pool can reach the target.** Ask who wins when the numbers run out. Let them run `one-pick-short`.

## Prerequisites

- Recursion that tries every choice.
- Keeping answers in a dictionary, or in an array.
- Bits of a number: testing one and setting one.
