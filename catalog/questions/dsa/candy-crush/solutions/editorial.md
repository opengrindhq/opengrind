## Repeat the crush and settle round until nothing lines up

Simulate the board. Each round has three steps, and the rounds repeat until one of them finds nothing to crush.

First, scan the whole board and mark every candy that sits in a line of three or more of its type. Look across each row, and look down each column, so that stacked lines count too. Check the board as it stands at the start of the round, and mark every candy in every line before anything is cleared.

Second, if no cell was marked, the board is stable, and you return it. Otherwise clear all the marked cells at once.

Third, let each column settle. Its candies drop to the bottom, keeping their order, and the empty cells stay at the top.

On the first example, `[[4, 2, 3, 1], [4, 2, 5, 1], [6, 6, 6, 1]]`, the first round marks row 2, which holds three 6s, and column 3, which holds three 1s. Those six cells clear. The 4s and 2s in the first two columns drop down one place each. Column 2 keeps its 3 and 5, which fall to the bottom two cells. The second round finds no line of three, so the board is stable.

Each round marks at least three candies, and the board starts with at most `m n` candies, so there are at most `mn / 3` rounds. Each round scans and settles the whole board. That gives O(m^2 n^2) time in the worst case, and O(mn) space for the working copy. At the limits, the rounds are quick because each one is a simple scan.
