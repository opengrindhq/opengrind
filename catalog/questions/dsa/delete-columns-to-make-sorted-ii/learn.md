## Pattern

Greedy: go through the columns from the left, decide each one once, and remember which neighbouring words are still tied.

## Key insight

Two neighbouring words are tied while they match on every column kept so far. Once a kept column puts them in order, no later column can change that. So a column has to go only when the letter drops in a pair that is still tied.

## Questions that lead there

1. Show `question`. Which column would you delete here, and what goes wrong if it stays?
2. How do you decide which of two words comes first in a dictionary? Which letters do you never look at?
3. If each word is in order with the one below it, what about the whole list?
4. Suppose you delete every column that is out of order on its own. Show `each-alone`, then step through it. Why did the second column not need to go?
5. Before any column is kept, what do you know about two neighbouring words? What would it take to put them in order for good?
6. Take the next column. In which pairs does a drop do harm, and in which is it harmless?
7. Show `open-pairs`, then step through it. At each step, ask for the decision before you show it. Why are some red letters crossed out?
8. In the first column, t comes before w. Why does that not put the top two words in order?
9. Could any other answer keep a column that we deleted? What do the two tied words look like in that answer?

## Traps

- **Judging each column alone.** Ask: "Which letter decided the order of these two words?" Step through the picture "Judging each column on its own", then let them run `settled-earlier`.
- **Letting a deleted column end a tie.** Ask: "If the column is gone, what do the two words look like now?" Let them run `deleted-column-settles-nothing`.
- **Ending a tie on equal letters.** Ask: "Both words have the same letter here. Which one comes first?" Let them run `equal-first-column`.
- **Treating equal letters as a drop.** Ask: "Are two equal words in order?" Let them run `equal-words`.

## Prerequisites

- How dictionary order compares two words: the first letter that differs decides.
- Two loops, one inside the other, over a grid.
