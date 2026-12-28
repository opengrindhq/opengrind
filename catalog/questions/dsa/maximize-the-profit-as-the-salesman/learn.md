## Pattern

Dynamic programming along a row of houses: one box for each house, filled from left to right, with the offers grouped by their last house.

## Key insight

If an accepted offer ends at this house, the rest of the gold comes from the houses before that offer starts. The most those can pay is one box, already filled in.

## Questions that lead there

1. Show `question`. Which of these offers can be accepted together, and what do they pay?
2. Would you accept the best paid offer first? Show `best-paid`, then step through it.
3. Suppose there were only the first few houses. What are the two things that can happen at the last of them?
4. If no accepted offer ends there, what is the most gold?
5. If an offer does end there, which houses are left to sell, and what is the most they pay?
6. Show `fill-boxes`, then step through it. Which box does each offer add its gold to?
7. How many times does this look at one offer? Show `looks`, then step through it.
8. At which house is an offer useful? Could you have each offer ready there? Show `group`, then step through it.
9. What changes in the walk, and what stays the same? Show `own-list`, then step through it.

## Traps

- **Accepting the best paid offer first.** Ask what the big offer stops you from selling. Let them run `cheap-middle-greedy-trap`.
- **Accepting the offer that ends first.** Ask whether ending early means paying well. Let them run `whole-row-beats-parts`.
- **Adding the gold to the box under the offer's first house.** Ask whether that box may already count that house. Let them run `top-gold-limit`.
- **Leaving a box at zero when no offer ends there.** Ask what the most gold is if this house stays unsold. Let them run `unsold-middle`.
- **Accepting an offer without comparing.** Ask what a box should hold when the offer pays less than the box before. Let them run `cheap-spread-out`.
- **Keeping only one offer for each last house.** Ask what happens when two offers end at the same house. Let them run `gaps-between-offers`.

## Prerequisites

- Going through a list with one loop inside another, and counting the steps.
- A list of lists, with one list for each position.
- Filling a list of answers, each from earlier ones.
