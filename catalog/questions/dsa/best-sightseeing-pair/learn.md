## Pattern

A running maximum: split the pair's score into one part for each spot, then walk once and keep the largest earlier part.

## Key insight

Every earlier spot loses one point at each step walked, all of them together, so their order never changes. The one with the largest rating plus position is the best partner for every later spot.

## Questions that lead there

1. Show `question`. What makes a pair score well, and what makes it lose points?
2. How would you find the best pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for a route of 50,000 spots?
4. Fix the later spot. What does one earlier spot add to that pair? Show `falling-together`, the first row only.
5. Now add a second earlier spot. Can it ever catch the first one? Show the second row.
6. So how many earlier spots do we need to remember?
7. Which one number tells us which spot is ahead, wherever we are on the route? Show both rows carried back to the start.
8. At each spot, what do we do first: score it, or compare it with the carried spot? Show `one-walk`, then step through it.
9. In that walk, when does a new spot take over from the carried one?

## Traps

- **Pairing the two tallest spots.** Ask: "Do the two tallest spots always win, once the steps count?" Let them run `tall-spots-far-apart`.
- **Pairing a spot with itself.** Ask: "If you compare before you score, which spot might this one be paired with?" Let them run `self-pair-trap`.
- **Trying neighbours only.** Ask: "Can two spots far apart still make the best pair?" Let them run `ends-are-tall`.
- **Counting steps from the start of the route.** Ask: "Where does the walk between the two spots begin?" Let them run `tall-early-spot`.

## Prerequisites

- Walking a list while keeping the largest value seen.
- Splitting a sum into a part for each variable.
