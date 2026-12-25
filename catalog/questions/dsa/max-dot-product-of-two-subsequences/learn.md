## Pattern

Dynamic programming over two lists: a grid with a cell for every pair of beginnings, one from each list, filled from the shortest up.

## Key insight

Look at the last number of each beginning. Either the two are paired, or one of them is left out. A pair adds its product to the best score before both, or starts fresh when that score is negative. Leaving one out copies the cell above or the cell to the left. The largest of the three is the cell.

## Questions that lead there

1. Show `question`. Take the pair 4 and 5. Which numbers can still be paired after it?
2. Every choice has a last pair. If you knew the last pair, where could the pair before it come from?
3. Show `last-pair`, then step through it. At each step, ask which earlier pairs are looked at, and whether adding the best one helps.
4. How many cells does the last cell look at? What does that come to with 500 numbers in each list?
5. All those looks ask for one number. What could each cell hold, so that the number is ready to read?
6. Take the last number of each beginning. If both are used, can they be in different pairs? So what are the three choices?
7. The best score before both is -2. Should the new pair add it?
8. What is the best score when one list has no numbers yet? Is it zero?
9. Show `beginnings`, then step through it. Before each step, ask for the three choices and which one wins.
10. Which cell holds the answer, and which two pairs made it?

## Traps

- **Scoring one pair only.** Ask: "Can you add another pair after the first one?" Let them run `two-pairs-trap`.
- **Letting an empty choice count.** Ask: "What if every product is negative?" Let them run `all-negative-trap`.
- **Adding an earlier score that is negative.** Ask: "Does a score of -2 help the next pair?" Let them run `example-4`.
- **Reading the cell above in place of the one up and left.** That can use one number of the second list twice. Let them run `identical`.

## Prerequisites

- Two nested loops, and a grid filled row by row.
- Subsequences, and why the order of the chosen values matters.
