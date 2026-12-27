## Pattern

A two-player game on a row, where each turn takes from an end. Keep one number for each stretch of the row, and solve the stretches from short to long.

## Key insight

A turn is worth the total of what stays, minus the best gap the other player can get on what stays. What stays is always one unbroken stretch, so there are few different ones, and each needs solving only once.

## Questions that lead there

1. Show `question`. Alice takes the 5. How many points does she score, and why isn't it 5?
2. What would you try first? Taking the smaller end is the usual guess. Show `smaller-end` and step through it. Which turn cost Alice, and what did it uncover?
3. Following two scores is a lot. What one number tells the player to move how well they can do from here?
4. Your turn scores 10, and the other player's best gap on what stays is 1. How far ahead do you finish?
5. Show `every-game` and step through it. Why do the boxes stop at two stones? Which two boxes are the same, and why do they have the same gap?
6. After a few turns, what shape is the row that's left? How many different ones can there be?
7. Each turn needs the total of what stays. How can you get it without adding the stones up again? Show `totals`.
8. Which stretches must be solved before a stretch of three? Show `gaps` and step through it. What do the blue and orange cells hold?
9. Which cells are never read again once a length is finished? What does that save?

## Traps

- **Taking the smaller end each turn.** Ask: "What can the other player take once that stone is gone?" Let them run `smaller-end-trap`.
- **Scoring the stone taken.** The points are what stays. Ask what the first turn of `example-1` is worth, then let them run it.
- **Starting single stones at their own value.** Taking the last stone leaves nothing to score, so its gap is 0. Let them run `two-stones`.
- **Adding the other player's gap instead of subtracting it.** Ask: "If they do well after your turn, is that good for you?" Let them run `example-1`.
- **Totals that are off by one.** Counting the stone just taken gives too many points. Let them run `two-equal`.
- **Trying every line of play with no saved answers.** It is right but far too slow. Let them run `medium-random`.

## Prerequisites

- Arrays and running totals.
- Recursion on a smaller version of the same problem.
- Filling a table from smaller answers.
