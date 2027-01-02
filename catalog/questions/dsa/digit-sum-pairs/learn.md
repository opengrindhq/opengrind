## Pattern

One pass over the list, with a count for each digit sum already passed.

## Key insight

A number makes one pair with every earlier number that has its digit sum. So it adds as many pairs as there are such numbers, and a running count for each digit sum gives that without looking back.

## Questions that lead there

1. Show `question`. What is the digit sum of each number, and which pairs match?
2. How would you count the pairs with no cleverness at all? Show `compare-all`, then step through it.
3. How many cells of the grid does one comparison settle? How many cells are there for 100,000 numbers?
4. Take 30, with digit sum 3. How many pairs does it make with numbers before it?
5. Did you need to know which numbers those are, or only how many?
6. What could you keep as you walk, so that one look gives that number?
7. Show `count-sums`, then step through it. When seen has no count for a digit sum, which cells does that rule out?
8. What do the numbers in the "matches before" row add up to, and why?
9. Should you read the count before or after raising it? What would happen with a list of one number?
10. What do you return when the total is 0?
11. How many different digit sums can there be for values up to a billion?

## Traps

- **Raising the count first.** Ask: "Can a number pair with itself?" Let them run `single-value`.
- **Returning 0.** Ask: "What should the answer be when nothing matches?" Let them run `two-no-pair`.
- **Counting groups, not pairs.** Ask: "How many pairs do four matching numbers make?" Let them run `all-same-sum`.
- **Counting each pair in both orders.** Ask: "Is 5 with 14 a different pair from 14 with 5?" Let them run `two-same-sum`.
- **Adding digits until one is left.** Ask: "Is the digit sum of 58 equal to 13, or to 4?" Let them run `typical`.

## Prerequisites

- Lists, and a single pass over them.
- Taking a number's digits apart with division and remainder.
- Reading and changing a count in a dictionary or map by its key.
