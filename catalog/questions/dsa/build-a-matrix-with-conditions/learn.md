## Pattern

Topological sort, run twice: one order of the numbers from the row rules, another from the column rules. Each number's two places give its cell.

## Key insight

A row rule says nothing about columns, and a column rule says nothing about rows. So the grid splits into two orders. For each order, count how many arrows still reach each number, and take a number when its count is zero. If an order comes out short, the rules loop and no grid exists.

## Questions that lead there

1. Show `question`. Which numbers could sit in the top row, and how can you tell from the arrows?
2. Does a row rule say anything about a column? What does that let you do?
3. How would you build the row order with no cleverness at all? Show `rescan`, then step through it. Before each step, ask who still waits.
4. How many times did `rescan` read each rule? What work is done again?
5. When you take one number, which other numbers could become free? Which ones can't have changed?
6. What is the least you must remember about each number to know when it is free?
7. Show `take`, then step through it. Before each step, ask which counts drop and who joins the queue.
8. You have a row order and a column order. Where does the number 1 go? Show `place`, then step through it.
9. What if 2 must sit above 3 and 3 must sit above 2? Show `stuck`, then step through it. What should the code return, and how does it know?
10. Could one order serve both lists? Show `one-order`, then step through it. Ask which rule breaks, and why.

## Traps

- **One order for both.** Ask: "Did anything in the row order read the column rules?" Let them run `cols-disagree`.
- **Adding the numbers never taken when an order comes out short.** Ask: "Why were those numbers never taken?" Let them run `no-cycle-trap`.
- **Checking only the row order's length.** Ask: "Which list can hold a loop?" Let them run `column-loop-hidden`.
- **Leaving out numbers that no rule names.** Ask: "Where do those numbers join the queue?" Let them run `unrelated-numbers`.
- **Counting a repeated rule every time but crossing it off once.** Ask: "If a rule appears three times, what is the count, and how often does it drop?" Let them run `repeated-conditions`.

## Prerequisites

- Graphs with arrows, stored as a list of the numbers each one points at.
- A queue: add at the back, take from the front.
