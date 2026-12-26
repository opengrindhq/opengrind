## Pattern

A two-player game where each move leaves a smaller pile. Decide who wins from the small piles up, then look for a rule and prove it.

## Key insight

A pile wins when some move leaves the opponent a pile that loses. One stone or an even pile can be taken whole. Three can only leave 2 or 1, and both win, so three loses. Every odd pile from five up can leave three. So three is the only pile that loses.

## Questions that lead there

1. Show `question`. Which takes are allowed from a pile of 5, and what does each leave?
2. Who loses when there are no stones left, and why?
3. Who wins from 1 stone? And from 2?
4. If you know the winner for every smaller pile, how do you decide the next one? Show `smaller-first`, then step through it.
5. Is one good move enough to win? What must you check before you say a pile loses? Stop at 3.
6. The pile of 5 can't be taken whole. Which move wins, and what does it leave?
7. Deciding every pile up to a billion is too slow. Which piles can always be taken whole? Show `only-three` with its first group only.
8. Why does 3 lose? Show the second group.
9. What do you take from 7, and from 9, to leave 3? Show the last group.
10. Is there any pile outside these three groups? So what single check is left?

## Traps

- **Every multiple of three loses.** The guess copies the 3 without its reason. Ask what the player to move can take from 6. Let them run `six-stones`.
- **One stone loses.** Ask what the player to move does with the last stone. Let them run `one-stone`.
- **The first player always wins.** Ask for a good move from 3. Let them run `three-stones`.
- **Every odd pile loses.** Ask what is left after taking 2 from 5. Let them run `five-stones`.

## Prerequisites

- Odd and even numbers.
- Filling a list from its smallest case up.
