## Pattern

Greedy after sorting: work out what each pick is worth on its turn, show that the happiest child should go first, then sort once.

## Key insight

Every child still waiting loses 1 a turn, but a less happy one reaches 0 first. So it never loses more by waiting, and the happier child goes first. Counting turns from 0, the child picked on turn t is worth its happiness minus t, never below 0.

## Questions that lead there

1. Show `question`. If you pick the happiest child first, what happens to the rest?
2. How would you play the game by hand? Show `simulate`, then step through it.
3. Look at the child who starts at 2. What happens to it, and what happens after it reaches 0?
4. How many children does each turn look at? How much work is that for 200,000 children and as many turns?
5. One child has 5 points and another has 2. One is picked on turn 1 and the other on turn 3. Who should wait? Show `wait`, one grid at a time.
6. When does the order of two picks make no difference to the total?
7. Does the order of the children still waiting ever change? So do you need to search again each turn?
8. Counting turns from 0, how many points has the child picked on turn 2 lost? Show `walk`, then step through it.
9. What is a child worth when it has waited more turns than it has points? Show `floor`, then step through it.

## Traps

- **Forgetting to stop at 0.** Ask what a child who has run out is worth. Let them run `no-floor-trap`.
- **Forgetting the wait.** Ask whether the children still waiting lose anything. Let them run `ignore-decrement-trap`.
- **Sorting the wrong way round.** Ask which children should be picked while they are still worth the most. Let them run `increasing-six`.

## Prerequisites

- Sorting a list and reading it from the largest value down.
- Trading two choices in a plan and comparing the totals.
