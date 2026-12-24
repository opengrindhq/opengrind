## Pattern

Walk a tree of digits in order, finding each next number from the current one instead of sorting.

## Key insight

Numbers that begin the same way sit together: a number comes first, then every number that begins with it. So the next number is one digit longer if that fits in n. If not, it is one more, after dropping the last digits of any group that is finished.

## Questions that lead there

1. Show `question`. Why does 10 come before 2?
2. How would you get this order with no cleverness at all? What does it cost?
3. Which numbers begin with 1 when n is 12? Where do they all sit in the answer?
4. What if you drew a line from each number to the numbers one digit longer that begin with it? Show `digit-walk`, then step through it.
5. What does the walk have to remember to get back from 12 to 1? Can you get that from 12 itself?
6. You are at 1. How do you work out the next number? You are at 10. How now? Show `next-number`, then step through it.
7. When does adding one give the wrong number? Show `back-up`, then step through it.
8. With n = 999, what comes after 199? How many digits do you drop?
9. One step may drop several digits. Why is the whole walk still linear?

## Traps

- **Numeric order.** Ask whether 10 comes before 2 in their output. Let them run `eleven`.
- **Dropping a digit without adding one.** Ask what comes after 12 when n is 12, and whether it is in the list already. Let them run `twelve`.
- **Forgetting to go back at n.** Ask what adding one to n gives. Let them run `hundred`.
- **Dropping only one digit.** Ask what comes after 199. Let them run `nine-nine-nine`.

## Prerequisites

- Comparing strings one character at a time.
- Integer division and remainder by ten.
- A tree, and visiting a node before its children.
