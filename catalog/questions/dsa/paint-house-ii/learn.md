## Pattern

Dynamic programming along a row, with one best total for each state the last item can be in. Here the state is the last house's color. Then a shortcut: the best of a row with one item left out needs only the row's two smallest values.

## Key insight

The next house can clash with only one color. So it builds on the cheapest total of the house before, and in that total's own color, on the second cheapest. No other total can matter.

## Questions that lead there

1. Show `question`. If house 0 takes color 0, what does that rule out for house 1? If there were a house 2, would it rule out anything there?
2. Would you give each house its cheapest allowed color? Show `greedy`, then step through it. What did the first choice not know?
3. If no color is safe to pick by its cost, what do you have to try?
4. Show `every-painting`, then step through it. What does the number in each box mean? Which questions come up twice, and do their answers change?
5. How many different questions are there for one house? How many paintings are there for 100 houses in 20 colors?
6. Now go along the row instead. What would you want to know about the houses so far, for each color of the last one?
7. Show `totals`, and step to house 1. Which totals above may the new one use, and why not the third? Why take the smallest?
8. Step through the rest. For one house, which total above gets picked again and again? Which color can't pick it?
9. So how many totals from a line does the next house need? What else must you remember about the cheapest one?
10. Show `two-totals`, then step through it. Why is a crossed-out total safe to forget?
11. Which total is the answer? How long does each house take now?

## Traps

- **Taking the cheapest color each time.** Ask: "What does that color cost the next house?" Let them run `greedy-trap`.
- **Adding the cheapest total to every color.** Ask: "Which color did that total end in? Can this house have it too?" Let them run `same-color-trap`.
- **Losing the old cheapest in a one-pass scan.** Ask: "When a smaller total turns up, what happens to the one it replaces?" Let them run `example-4`.
- **Wanting the second cheapest to be strictly larger.** Ask: "What if two colors have the same total?" Let them run `ascending-rows`.

## Prerequisites

- Loops over a list of rows.
- Recursion, and why working out the same answer twice is wasteful.
- Finding the smallest and second smallest of a list in one pass.
