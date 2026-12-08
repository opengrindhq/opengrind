## Pattern

Listing every unordered choice of three items from one table, each with a total for its three values.

## Key insight

A set of three has six arrangements, so keep only one of them: each name must come after the one before it in plain text order. That rule stops a topping from pairing with itself and stops a set from repeating. Sort on the numeric total, not on the printed text.

## Questions that lead there

1. In the example, how many sets of three can you make from four toppings? List them.
2. Take Basil, Corn and Olive. In how many orders could you write those three names? Which one order would you keep?
3. If a topping could be matched with itself, what would a three-topping table produce? Does that make sense as a set?
4. Suppose the second name only has to differ from the first. Which sets come back more than once, and why?
5. Of the six orders for one set, you keep only one. What test on the names in the join could let just that one order through?
6. Two sets both total the same amount. Which should come first, and what does the statement say to compare?
7. If you sort the printed totals as text, where does 8.75 land next to 14.50? What should you sort on instead?

## Traps

- **Repeated arrangements.** They list the same three toppings in several orders. Ask: "How many rows does Almond, Brie and Cress give in your output?" Run `permutations-many`.
- **Pairing a topping with itself.** They use a non-strict comparison, so one name repeats. Ask: "With only three toppings, can a set show the same name twice?" Run `self-pair-check`.
- **Text sort of totals.** They sort the printed total as text, so the order goes wrong when widths differ. Ask: "What order does your sort put 8.75 and 14.50 in?" Run `wide-totals`.
- **Ties in reverse.** They break ties on the combination from Z to A. Ask: "Among sets that all total 4.00, which name list should come first?" Run `tie-break-order`.

## Prerequisites

- Joining a table to itself by matching a column against the same column.
- Comparing text values with greater-than in a join condition.
- Adding numbers from several columns and formatting the result with printf.
- Sorting by more than one column with ORDER BY.
