## Pattern

2D prefix sums make any square's total four reads. Binary search on the answer then picks which sides to check.

## Key insight

No cell is negative, so a smaller square inside one that fits also fits. The sides split once, into those that fit and those that are too big. One side tried settles every side before it or after it.

## Questions that lead there

1. Show `question`. Which cells does the green square hold, and what do they add up to? Why isn't the answer 3?
2. With no cleverness at all, how would you check every square? What work do two neighbouring squares repeat?
3. Suppose each entry holds the total of everything above and to the left of one place. How would you get a new total from the ones already stored? Show `build`, then step through it.
4. Why is the pink part taken away?
5. Now take a square that starts in the top-left corner. Which entry holds it? Show `largest-first` and step through the first two squares.
6. What else does the green entry hold when the square starts further right, or further down? Step on.
7. In step 5 both strips are there. Which cell went twice, and how do you put that right?
8. The walk checks sides 5, 4 and 3 in turn. How many sides could that be in a 300 by 300 grid?
9. A square of side 3 fits. What can you say about side 2, without checking it? Show `smaller-fits`, one stage at a time.
10. And if no square of side 4 fits, what about side 5?
11. So which side should you try first? Show `halve-sides`, then step through it.
12. When a side fits, why does `low` move onto it and not past it?

## Traps

- **Testing for less than the threshold.** Ask: "Is a sum equal to the threshold allowed?" Let them run `exact-fit-trap`.
- **Forgetting the shared corner.** Ask: "Which cells did you take away twice?" Let them run `no-fit`, where the total of the last cell comes out too small.
- **Checking only squares that start in the top-left corner.** Ask: "Where else can a square of this side start?" Let them run `best-inside`.
- **Stopping one row or column short.** Ask: "What is the last row a square of side 3 can start in?" Let them run `value-limit-grid`.
- **Rounding the middle down.** Ask: "With low 0 and high 1, what is mid, and where does low move?" Let them run `single-zero`, which never ends.
- **Starting low at 1.** Ask: "What if not even one cell fits?" Let them run `single-over`.

## Prerequisites

- Grids as lists of rows, and nested loops over them.
- Running totals over one list, and a range as one total minus another.
- Binary search on a sorted list.
