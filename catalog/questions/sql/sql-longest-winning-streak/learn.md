## Pattern

Finding the longest run of the same result in an ordered list, for each person in a table.

## Key insight

A run of wins is broken by any result that is not a win. Wins that sit between the same two breaks belong together. Find a label that stays the same across one run and changes at each break, then count each run and keep the largest.

## Questions that lead there

1. Take Mira. Write her six results in match order. Which matches make up each run of wins?
2. What sits between her first run and her second? Which result ends the first run?
3. If you counted all her wins, how many would you get? Is that the longest run?
4. Look at Rosa. Does a draw between two wins end the run? What does the rule say?
5. Pia never wins. What should her row show, and would a plain filter on wins still show her?
6. Can you give every match in one run the same label, so that a new label starts after each break?
7. Once each run has a label, how would you count the wins under each label and pick the largest for each player?

## Traps

- **Counting all the wins.** They add up a player's wins instead of the run. Ask: "Does Vic's total match his longest run?" Let them run `two-equal-streaks`.
- **Letting a draw pass.** They treat a draw like a win inside a run. Ask: "What does Rosa's draw do to her streak?" Let them run `draws-in-middle`.
- **Dropping players with no wins.** Their result only holds players who won at least once. Ask: "Is Pia in your result? Should she be?" Let them run `no-wins`.

## Prerequisites

- Grouping rows by a column and counting them.
- Numbering or ordering the rows inside each player.
- Reading a result column that holds one of three letters.
- Keeping every row of a list, even when nothing matches it.
