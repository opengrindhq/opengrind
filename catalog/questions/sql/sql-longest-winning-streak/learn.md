## Pattern

Find the longest run of one kind of row, for each person, when no column says where a run starts or ends.

## Key insight

A run ends at every result that is not a win. So a running count of those results stays the same through a run and goes up between runs. That count is a label for the run. Wins of one player with the same label are one run, and then it is only a count and a maximum.

## Questions that lead there

1. Look at Asha's results in match order. Where does each run of wins start and stop, and how long is each? Does the missing match number end a run? (picture: results)
2. Suppose you count all of Asha's wins. What do you get, and why is it not the longest run? What would each group have to be instead? (picture: total)
3. What always stands between two runs? If you count those results as you go down the rows, what happens to the count inside a run, and what happens between runs? (picture: labels)
4. Now put both players' rows in match order. If they share one count, what does Ben's loss do to Asha's run? (picture: shared-count)
5. Suppose only a loss moves the count. Which of Asha's wins end up with the same number, and should they? (picture: draw)
6. Could you make a label from the match numbers instead, by taking away each win's place among the wins? What happens where a number is missing? (picture: gap)
7. When can the draws and losses be dropped, before the count or after it? What do you group by then, and what do you take from the groups? (picture: runs)
8. Who has no row among the runs? Which list should the answer start from so that everyone comes back? (picture: everyone)

## Traps

- **Counting all the wins.** They add up every win of a player. Ask: "Vic wins two, loses one, then wins two more. How long is Vic's longest run?" Let them run `two-equal-streaks`.
- **Sharing one count between players.** Another player's loss moves the count in the middle of a run. Ask: "Ben loses match 4. Can that end Asha's run?" Let them run `two-players`.
- **Letting a draw pass.** Only a loss moves their count, so a draw joins two runs. Ask: "What does Rosa's draw do to the run before it?" Let them run `draws-in-middle`.
- **Making the label from match numbers.** They subtract each win's place from its match number, so a missing number cuts a run. Ask: "Dee wins matches 2 and 5, and there is no row between them. Is that one run or two?" Let them run `gapped-numbers`.
- **Losing players with no wins.** Their answer starts from the runs, and a player who never wins has none. Ask: "Is Pia in your result? What should Pia's row say?" Let them run `no-wins`.

## Prerequisites

- Grouping rows by two columns and counting each group.
- A running total with a window function, at least in outline.
- Splitting a query into named steps.
- Keeping every row of one table in a join, even when nothing matches it.
