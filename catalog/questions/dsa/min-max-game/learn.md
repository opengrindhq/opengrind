## Pattern

Simulation: play the rounds exactly as described, one pair at a time, then reuse the same list to save space.

## Key insight

The rule depends on a pair's number within its round, never on the round. Pair `i` reads positions `2 * i` and `2 * i + 1`, so its result can go in slot `i` without losing an unread number.

## Questions that lead there

1. Show `question`. Which pairs keep their smaller number, and which keep their larger one?
2. What list does the first round leave? How many numbers does it hold?
3. When the second round begins, what number does its first pair get?
4. Which two positions does pair `i` read? Show `new-list`, then step through its first round.
5. When do the rounds stop? Step through the rest of `new-list`.
6. Each pair removes one number. How many pairs are there in the whole game?
7. What takes extra space here?
8. Suppose pair `i` stores its number in slot `i` of the same list. Which pair needed the old number there?
9. Is that number ever still unread? Show `same-list`, then step through it.
10. After a round, which slots still count?

## Traps

- **Switching the rule once per round.** Ask: "Within one round, do all the pairs keep the same kind of number?" Let them run `round-flip`.
- **Swapping the two rules.** Ask what the very first pair keeps, and what number it has. Let them run `one-round`.
- **Filling the slots from right to left.** Ask which pair still needs the number being replaced. Let them run `three-rounds`.
- **Letting pairs overlap.** The code compares each number with the one after it. Ask how many pairs a number may belong to. Let them run `descending-eight`.

## Prerequisites

- Reading a list by position, with a loop inside a loop.
- Telling even numbers from odd ones with the remainder after dividing by 2.
