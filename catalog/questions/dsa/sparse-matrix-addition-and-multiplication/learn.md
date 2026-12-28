## Pattern

Sparse matrix: keep only the nonzero entries in a map keyed by position, and let each entry go straight to the few others it can meet.

## Key insight

A product with a zero in it changes nothing. A nonzero value in column k of the stored matrix is only ever multiplied by row k of the other one. So group the other matrix's entries by row, and each stored entry finds everything it needs in one list.

## Questions that lead there

1. Show `question`. How does the tinted row and the tinted column give the tinted cell?
2. Two matrices of 1000 by 1000 have 20,000 values each. How many products does the school rule form? How many of the numbers it reads are zero?
3. Start with adding. At which positions can the sum be anything but zero?
4. How would you keep a total for only those positions? Show `merge`, then step through it.
5. At (0, 0) the total became 0. What should the answer say about that position?
6. Now multiplying. Take the 3 at row 0, column 1 of the stored matrix. Which numbers of the other matrix does it ever meet?
7. Show `every-product` up to all the products. Which of them can change the answer? Now show the last stage.
8. Each stored entry needs one row of the other matrix. Its entries come in any order, so how do we get a row quickly? Show `group`, then step through it.
9. A value at (i, k) is multiplied by one at (k, j). Where in the answer does the product go? Show `walk`, then step through it.
10. The total at (0, 1) reached 0 in the middle of the walk. Could it still change? When can we safely decide to leave it out?
11. What does the whole walk cost, and when does it save nothing?

## Traps

- **Returning zeros from a sum.** Two values can cancel. Ask: "Is 5 + -5 an entry?" Let them run `cancel-trap`.
- **Returning zeros from a product.** Dropping zeros in the sum but not in the product is a common half fix. Let them run `product-cancels`.
- **Writing over a total.** Two products can land on the same position. Let them run `row-vector`, where only one of the two products survives.
- **Matching column with column.** The stored entry's column picks a row of the other matrix. Grouping the other matrix by column goes wrong on `wide`.
- **Adding into the stored matrix.** Without a copy, the next call starts from the sum. Let them run `one-cell` and look at what the product used.
- **Returning entries in the order they were found.** The answer is sorted by row, then column. Let them run `tall-thin`.

## Prerequisites

- Maps, also called dictionaries: looking up and changing a value by its key.
- Matrix addition and multiplication on small examples.
- Writing a class with a constructor and methods.
