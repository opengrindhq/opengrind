## Pattern

Count by remainder, then combine the counts. When only the remainder of a sum matters, numbers with the same remainder can stand in for each other.

## Key insight

A sum is a multiple of 3 exactly when its remainders add up to a multiple of 3. Only six mixes of remainders do that, so three counts are enough to count every group.

## Questions that lead there

1. Show `question`. What makes one group count and another not?
2. How would you count them with no cleverness at all? Show `every-group`, then step through it.
3. How many groups of three is that for 100,000 numbers?
4. Cut 7 into threes. What is left over? Show `rests`, the first stage only.
5. Add 7, 4 and 1. Which squares decide whether the sum is a multiple of 3? Now show the leftovers of all three, then of two.
6. What can a number leave when you divide it by 3? How many mixes of two or three of those are there?
7. Which mixes add up to a multiple of 3? Let them list some, then show `mixes` to the end.
8. So what do you need to know about the list? Show `sort-out`, then step through it.
9. Two numbers leave 0. How many pairs do they make, and why do we halve? Then show `add-up`, and step through it.
10. What does the product give when a row has too few numbers?

## Traps

- **Forgetting three equal remainders.** Ask: "Can three numbers that all leave 1 add up to a multiple of 3?" Let them run `triple-ones`.
- **Counting two numbers with the same remainder as a pair.** That works only for remainder 0. Ask what 1 + 1 leaves, and let them run `two-ones`.
- **Not dividing by the number of orders.** Ask how many pairs two zeros make. Let them run `two-zeros`.
- **32-bit products.** Ask how large the count gets when 100,000 numbers share a remainder. Let them run `all-max-row`.

## Prerequisites

- The remainder of a division, and the `%` operator.
- How many ways there are to choose two or three things from a set.
