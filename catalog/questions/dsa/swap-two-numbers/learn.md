## Pattern

Bit tricks: XOR two values to get their difference, then use that difference to turn each value into the other.

## Key insight

XOR gives a one in each binary column where two numbers differ. XOR with that difference flips exactly those columns, so it turns either number into the other. With the difference in x, the next step makes y the old x, and the last step makes x the old y.

## Questions that lead there

1. Show `question`. What would you write if a third variable were allowed? What is it for?
2. Now drop it. If you copy y into x first, what does each variable hold? Show `copy-loses` and step through it.
3. So the first step must lose neither value. If you know 6, what else must you know to get back to 10?
4. Write 10 and 6 in binary. In which columns do they differ? Which operator gives a one in exactly those columns?
5. Show `three-steps` and take the first step. x now holds the difference. What happens to y if you flip its digits in those columns?
6. Step on. y is now the old x, and x still holds the difference. How do you get the old y back?
7. Step to the end. What goes in the returned list, and in which order?
8. What does x hold after the first step if the two values are equal? Does the swap still work?

## Traps

- **Copying over a value.** Ask: "After the first copy, where did the old x go?" Go back to the picture of the two copies, then let them run `smallest-pair`.
- **Multiplying, then dividing.** Ask: "What is the product when one value is zero, and what do the later steps divide by?" Let them run `zero-first`.
- **Returning the old order.** The three steps already swapped the variables. Ask: "What does x hold now?" Returning y first undoes the swap. Let them run `example-1`.

## Prerequisites

- Whole numbers in binary.
- That an assignment replaces what the variable held, and that assignments run in order.
