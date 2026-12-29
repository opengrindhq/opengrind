## Pattern

Binary search on the answer, with a check that looks at a few cells instead of the whole grid.

## Key insight

With `x + y` and `x - y` as coordinates, each variant's reach is a square. A group of squares overlaps in a box, and the box's first corner comes from the starts themselves.

## Questions that lead there

1. Show `question`. When does a cell hold variant A on day 3? Do we have to spread anything to know?
2. How would you find the first day with no cleverness at all? Show `count-cells`, then step through it.
3. Which cells turned green at the end? Were any of them starts?
4. How many cells is that when the starts are 20,000 apart?
5. What shape does one variant's reach have? Where do two of those shapes cross?
6. Show `turn-grid`, then step through it. What did the diamond become?
7. What are the dots? What do `x + y` and `x - y` have in common for a real cell?
8. Four squares overlap in a box. Which starts decide its first corner? Show `first-corner`, then step through it.
9. On day 2 the squares share a spot. Why is the answer not 2?
10. How many corners are there to try, if each side comes from one start?
11. Look back at the most in one cell each day. Can it ever go down? What does that let us do with the days?
12. Show `halve-days`, then step through it. Why does a day that works stay in the range?

## Traps

- **Taking a spot that isn't a cell.** Ask: "Which cell has a sum of 0 and a difference of 1?" Let them run `square-corners`: if squares that overlap are taken as enough, with no real cell checked, the answer comes out as 1, not 2.
- **Trying only the starting cells.** Ask whether the green cells were starts. Let them run `vertical-pair`: the two starts meet halfway, on day 3, and not on day 6.
- **Taking both sides of the corner from the same start.** Ask which starts gave the blue and orange sides. Let them run `corner-box`: no start has both the largest sum and the largest difference.
- **Dropping a day that works.** Moving the top of the range to just below a day that works can lose the answer. Let them run `plus-shape`: it returns 0, not 1.
- **Giving up when the corner is a dot.** The spot beside it may still be in the box. Let them run `example-4`: without the step across or down the answer comes out as 4, not 3.

## Prerequisites

- Binary search for the first value that works.
- Distance on a grid when moves are up, down, left and right.
- Odd and even numbers under addition and subtraction.
