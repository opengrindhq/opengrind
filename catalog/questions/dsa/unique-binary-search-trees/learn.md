## Pattern

Split on the root. The two sides are independent, so their counts multiply, and the smaller counts get reused.

## Key insight

Once a shape is fixed, the search rule decides every value, so only the number of values matters. A root with i values on its left leaves size - 1 - i values on its right. The left shapes and right shapes combine freely, so one root gives a product of two counts. Add those products over every root.

## Questions that lead there

1. With two values, how many trees can you draw? Which value is the root in each?
2. Once the root is chosen, do the actual values change how many shapes the two sides can take?
3. For a root with i values on its left, how many shapes can the left side take? The right side?
4. If the two sides are chosen separately, how many combined trees does one root give?
5. Which roots do you have to try? Does that depend on n?
6. The two sides are smaller trees. If you stored the counts for smaller sizes as you went, what could you reuse?

## Traps

- **Starting the empty side at 0.** Ask: "How many shapes does a side with no values have?" Let them run `example-2`.
- **Overflow in the closed form.** Ask: "How large does the running product get before you divide?" Let them run `fifteen-nodes`.

## Prerequisites

- Recursion, and why one call can reuse the answers of smaller calls.
- Multiplying and adding counts for choices that do not affect each other.
