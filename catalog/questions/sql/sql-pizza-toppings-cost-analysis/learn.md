## Pattern

List every unordered choice of three rows from one table, by joining the table to itself.

## Key insight

Three names have six orders, but only one of them runs from A to Z. Ask for each name to come after the one before it, and each set is built once, with its names already in the order to print. Sort by the total as a number, rounded to the cent, and use the printed text only for showing.

## Questions that lead there

1. The menu has four toppings. Leave out one at a time: how many sets of three do you get? (picture: menu)
2. If the three names only have to differ, how many times does Basil, Crab, Feta come back? (picture: arrangements)
3. What could you ask of b and a, and of c and b, so that only one of those rows passes? (picture: arrangements)
4. Kale is last from A to Z. What happens to a row that starts with Kale, and to a pair that ends in it? (picture: build)
5. On a menu of only Fig, Ham and Kale, what does "at least as large" let in that "larger" does not? (picture: itself)
6. Compare topping_id in place of the names. You still get four rows, so what is wrong with them? (picture: by-id)
7. The first and last sets add the same three amounts. Why might the two sums still differ, and what fixes it? (picture: sums)
8. Sort the printed totals as text. Why does 5.40 come out on top? (picture: text-order)
9. Two sets tie at 12.70. Which one goes first, and what in the query decides it? (picture: ties)

## Traps

- **Every order of a set.** The candidate asks only that the names differ. Ask: "How many rows does the set Almond, Brie, Cress give?" Let them run `permutations-many`.
- **A topping with itself.** The candidate lets a name equal the one before it. Ask: "With three toppings on the menu, how many rows should come back?" Let them run `self-pair-check`.
- **Comparing ids.** The candidate asks for a larger topping_id each time, so the names come out in the order they were added. Ask: "Read me the names in your first row. Are they from A to Z?" Let them run `same-total-two-ways`.
- **Sorting the text.** The candidate sorts by the printed total. Ask: "Where does 8.75 land next to 14.50?" Let them run `wide-totals`.
- **Sorting the plain sum.** The candidate sorts before rounding, so equal totals fail to tie. Ask: "Are your two sets at 12.70 really equal?" Let them run `same-total-two-ways`.
- **The tie the wrong way.** The candidate orders tied sets from Z to A. Ask: "Three sets cost 4.00. Which comes first?" Let them run `tie-break-order`.

## Prerequisites

- Joining a table to itself, with a short name for each copy.
- Comparing text with `>`, which follows plain text order.
- Joining text with `||`, and printing a number with two decimals with `printf`.
- Sorting by more than one column, each with its own direction.
