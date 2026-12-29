## Pattern

Greedy by difference: start from a plan that is easy to add up, then make the `k` changes that help most.

## Key insight

Let the second mouse eat every cheese. Switching one cheese to the first mouse changes the total by its first reward minus its second, whichever others switch. So the `k` biggest gains are the best choice, and no trade can beat them.

## Questions that lead there

1. Show `question`. If the first mouse could eat any number of cheeses, who would eat each one?
2. The first mouse must eat exactly `k`. Some cheeses are already handed out. What do you need to remember about them to go on?
3. A new cheese arrives and the first mouse's count ends at `j`. What could the count have been before? Show `count-table`, then step through it.
4. How many boxes is that for 100,000 cheeses and a `k` of 50,000?
5. What if the first mouse just takes the cheeses worth most to it? Show `favourites-first`, then step through it. Which cheese should it have left?
6. Suppose the second mouse eats everything. What does the total change by when one cheese switches? Show `gain-of-a-switch`, then step through it.
7. Does that change depend on which other cheeses switch?
8. So which `k` cheeses should switch, and how do you find them? Show `biggest-gains`, then step through it.
9. The last switch there loses a point. Why make it?
10. Trade a cheese you switched for one you left. Can the total go up?

## Traps

- **Taking the first mouse's favourites.** Ask what the second mouse would have had from those cheeses. Let them run `switch-trap`.
- **Switching only while it wins points.** Ask how many cheeses the first mouse must eat. Let them run `example-4`, where the third switch loses a point.
- **Sorting the gains from smallest to largest.** Ask which end of the list to take from. Let them run `example-4`.
- **Filling the row of totals from left to right.** Ask whether the box on the left already includes this cheese. Let them run `example-1`.

## Prerequisites

- Sorting a list of numbers and adding up its largest values.
- Negative differences: a gain below zero lowers the total.
- For the slower approach, filling a row of answers from the row before it.
