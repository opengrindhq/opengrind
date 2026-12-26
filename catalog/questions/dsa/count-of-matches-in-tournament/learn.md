## Pattern

Count something else that comes out the same. The matches are spread over uneven rounds, but each match has one loser, and the losers are easy to count.

## Key insight

Each match puts exactly one team out, and the cup ends with one team left. So there are `n - 1` matches, whatever the rounds look like.

## Questions that lead there

1. Show `question`. How many matches does this round play, and how many teams start the next one?
2. Show `rounds` at its start. What will the first row look like? Then step through it, and say each total before it appears.
3. Why does the row for 3 teams have an orange box, and what happens to that team?
4. Show `lost-bye`. What does this version do with the ninth team, and why is its total one too small?
5. Look at one single match, in any round. How many teams are still in the cup after it, compared with before?
6. Show `loser` at its start, with the same nine teams, then step through it. Can a team ever get two match numbers? Can a match have no column to write in?
7. At the end, which team has no match number? So how many matches were there?
8. Would the count change if other teams had won, or if another team had the bye?
9. What does this give for a cup of one team?

## Traps

- **Forgetting the bye.** Ask: "When the number of teams is odd, how many teams move on?" Let them run `nine-teams`.
- **Counting rounds.** Ask: "Does a round always have exactly one match?" Let them run `five-teams`.
- **Returning the number of teams.** Ask: "Does the champion ever lose?" Let them run `single-team`.

## Prerequisites

- Division with a remainder.
- Following a loop where a count shrinks at every pass.
