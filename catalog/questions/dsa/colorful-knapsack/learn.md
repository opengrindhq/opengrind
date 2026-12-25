## Pattern

Grouped knapsack: dynamic programming over the total weights that picks can reach, with exactly one stone taken from each color.

## Key insight

The colors still to come only care how much the picked stones weigh, not which stones they are. So all picks with the same total can share one mark, and there are never more marks in a row than `capacity` + 1.

## Questions that lead there

1. Show `question`. How would you find the best pick by hand? How many full picks are there?
2. Step through `picks`. What does a circle hold, and what does each line down choose?
3. Two circles are orange. Which stones made each one, and what do they have in common?
4. If there were a third color, what would the search do under each orange circle? How many picks are there with two stones in each of fifty colors?
5. So what does a later color need to know about the stones already picked?
6. Show `one-row-a-color` at its start. Why is only 0 marked before any color?
7. A new color arrives. Which row do we add its stones to, and why not to the row being filled? Step through to the new marks.
8. Why is a mark never copied straight down?
9. Two arrows land on 9. Do we lose anything by keeping one mark?
10. After the last color, which mark gives the smallest room?
11. Step through `too-heavy`. Why is it safe to drop a total over the capacity? What does an empty last row mean?

## Traps

- **Taking the lightest stone of each color.** Ask: "Does the lightest stone always leave the least room?" Let them run `trap-lightest`, then step through the picture that keeps the lightest stones.
- **Taking the heaviest stone that fits, color by color.** Ask: "What does your first choice leave for the next color?" Let them run `trap-heaviest-first`, then step through the picture that takes the heaviest first.
- **Marking new totals in the row being read.** Ask: "Could two stones of one color end up in the same total?" Let them run `example-3`.
- **Skipping a color that has no stones.** Ask: "Can a pick have one stone of every color if a color has none?" Let them run `no-stone-for-a-color`.

## Prerequisites

- Lists and nested loops.
- Recursion that tries each choice in turn, enough to read a small tree of calls.
- A list of true and false values, indexed by a number.
