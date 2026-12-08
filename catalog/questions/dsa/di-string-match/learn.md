## Pattern

Keep two boundaries on the range of free numbers, and move one of them each step.

## Key insight

An I needs the next number to be bigger, so the smallest free number is always safe to place. A D needs the next number to be smaller, so the largest free number is always safe. Two boundaries track what is still free.

## Questions that lead there

1. Before placing anything, which number could start the list if the first letter is I?
2. After an I, what do you know about every number still free?
3. After a D, what do you know about every number still free?
4. Which numbers are still free after each letter? Can you describe them by two numbers?
5. How many numbers are left at the end, and where should the last one go?

## Traps

- **Placing a number that repeats.** Ask what a D should take when smaller numbers have already gone. Let them run `trap-id`.
- **Taking free numbers in the wrong direction.** Ask which end of the free range an I should take. Let them run `all-increase-four`.
- **Forgetting the last number.** Ask how many numbers are placed by the letters alone. Let them run `single-increase`.

## Prerequisites

- Arrays built in order from the left.
- Reasoning about what remains after a choice.
