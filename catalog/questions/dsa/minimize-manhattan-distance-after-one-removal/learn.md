## Pattern

Turn each point into two numbers, so that the farthest pair is the larger of two spreads. Then try removing only the points at the ends.

## Key insight

The Manhattan distance between two points is the larger of their gap in x + y and their gap in x − y. So four ends decide the farthest pair, and only a point holding an end is worth removing.

## Questions that lead there

1. Show `question`. How many steps is it from A to C? Which pairs are the farthest apart?
2. How would you solve it with no cleverness at all? Show `every-removal`, then step through it.
3. How much work is that for 100,000 points?
4. Show `two-walks` up to the first map. What happens to x + y when you step right? When you step up?
5. Show the walk from A to C in the same picture. Why is the climb the same as the distance?
6. Show the walk from C to B. Why is the change in x + y smaller than the distance? What number would count every step? Show the rest of the picture.
7. So how can you get the largest distance without measuring a pair?
8. Which points set the two spreads? Show `ends`, then step through it.
9. What happens to the spreads if you remove D? So how many removals are worth trying in a long list?
10. Show `try-ends`, then step through it. Why does removing C help and removing A not?
11. What if you tried only the ends of x + y? Show `only-sums`, then step through it.

## Traps

- **Trying only the ends of x + y.** Ask: "Who holds the highest x − y, and did you try removing that point?" Let them run `trap-sum-only`.
- **Using the spreads of x and y themselves.** That finds the widest gap along one axis, not the distance. Let them run `example-1`: it gives 3, not 4.
- **Adding the x spread to the y spread.** Four different points can set those ends, so no pair needs to be that far apart. Let them run `example-2`.
- **Leaving the removed point in when measuring.** Nothing ever shrinks. Let them run `far-corner`.
- **Removing either end of the farthest pair without comparing.** One end can be much better than the other. Ask them to try both ends on `example-3`: dropping a (5, 5) leaves 4, dropping (9, 5) leaves 0.

## Prerequisites

- Finding the smallest and largest value in one pass.
- Manhattan distance: the gap in x plus the gap in y.
