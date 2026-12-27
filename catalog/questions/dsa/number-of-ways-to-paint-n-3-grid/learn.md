## Pattern

Dynamic programming over a few states. Keep one count for each kind of last row, and update both once per extra row.

## Key insight

How many rows fit under a row depends only on its kind: two colors or three. So all the paintings of one height can be replaced by two counts. Under a two-colored row fit three two-colored and two three-colored rows. Under a three-colored row fit two of each.

## Questions that lead there

1. Show `question`. Which cells limit the color of a cell in the middle of the grid?
2. How many ways are there to paint one row on its own? Can you sort them into two kinds?
3. How would you count the paintings of two rows with no cleverness at all? Show `every-pair`, then step through it.
4. How many paintings would that build for ten rows?
5. You have a painting and want to add one row. Which part of the painting do you need to look at?
6. Look at the last step of `every-pair`. How many green cells does each top row have? What do the top rows with five have in common?
7. Show `rows-below`. Which rows fit under R Y R? Which fit under R Y G, and why is one kind short?
8. Why must every other two-colored row give the same numbers as R Y R?
9. So what is the least you need to keep about the paintings of one height?
10. Show `two-counts`, then step through it. Where does each part of the blue sum come from? How is the other column added up?
11. Why do the two counts at the end add up to the answer, with nothing counted twice?

## Traps

- **Replacing a count too early.** Ask: "When you work out the three-colored count, is the two-colored count still the old one?" Let them run `example-4`.
- **Adding n rows, not n - 1.** Ask: "How many rows are painted before the first step?" Let them run `one-row`.
- **Forgetting the last remainder.** Ask: "Each count is below the modulus. Is their sum?" Let them run `fourteen-rows`.
- **Multiplying in 32 bits.** Ask: "How big can three times a count get before you take the remainder?" Let them run `twenty-rows`.
- **Treating every row alike.** Ask: "Do five rows fit under R Y G too?" Let them run `three-rows`.

## Prerequisites

- A loop that updates two variables at once.
- What a remainder is, and that you can take it after each addition or multiplication.
