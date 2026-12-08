## Pattern

Game analysis on a single number: label each pile size as a win or a loss for the player to move, working up from the smallest.

## Key insight

A pile is a win for the player to move when some legal move leaves the opponent a losing pile. Even piles are wins, because taking the whole pile is a legal move. From an odd pile of at least five, taking down to three is a legal even move, and three is a loss because both of its moves leave a winning pile. So the only losing pile above zero is three.

## Questions that lead there

1. Who wins with zero stones, and why?
2. For each small pile, list the legal moves. Which of them leave a losing pile for the opponent?
3. Does an even pile always have a winning move? Which one?
4. Which odd piles have a winning move? Check five and seven.
5. Is there a pile where every legal move hands the opponent a win?
6. What does that one pile tell you about all the others?

## Traps

- **Guessing from the three.** Ask whether six stones is a multiple of three and also a loss. Let them run `six-stones`.
- **Thinking one stone loses.** Ask what the player to move can do with the last stone. Let them run `one-stone`.
- **Assuming the first player always wins.** Ask what happens with three stones. Let them run `three-stones`.

## Prerequisites

- Win and loss labels for positions in a game.
- Counting small cases by hand before looking for a pattern.
