## Pattern

Dynamic programming along a row, with one best total for each state the last item can be in. Here the state is the last house's colour.

## Key insight

The next house only cares about the colour of the house before it. So the least total for a house in one colour is its cost plus the smaller of the previous totals in the other two colours. Everything earlier can be forgotten.

## Questions that lead there

1. Show `question`. If house 0 is painted red, what does that rule out for house 1? What does it rule out for house 2?
2. Would you give each house its cheapest allowed colour? Show `greedy`, then step through it. What did the first choice not know?
3. If no colour is safe to pick by its cost, what do you have to try?
4. Show `every-painting`, then step through it. What does the number in each box mean? Which boxes are asked twice, and do their answers change?
5. Each new house doubles the paintings. How many different questions are there for one house?
6. Now go along the row instead. What would you want to know about the houses so far, for each colour of the last one?
7. Show `totals` at its start. Why are the first totals just the costs? Step once. Which totals above may the new one use, and why not the third?
8. Why can we forget the larger of the two? Step through the rest.
9. How many totals do you still need once a house is done?
10. Which total is the answer, and why that one?

## Traps

- **Taking the cheapest colour each time.** Ask: "What does that colour cost the next house?" Let them run `greedy-trap`.
- **Using the smallest of all three totals.** Ask: "If the smallest total ended in red, can this house be red?" Let them run `same-cheap-trap`.
- **Replacing a total before the others read it.** Ask: "When you work out blue, is the red total still the old one?" Let them run `example-1`.
- **Returning the total for one colour.** Ask: "Does the last house have to be red?" Let them run `example-1`.

## Prerequisites

- Loops over a list of rows.
- Recursion, and why working out the same answer twice is wasteful.
- Updating several variables that depend on each other.
