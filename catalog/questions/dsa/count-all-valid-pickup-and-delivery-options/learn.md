## Pattern

Count by building the answer one piece at a time. Each new piece multiplies the count by the same number of ways, whatever is already there.

## Key insight

Every valid list for the earlier orders has the same length, so each one has the same pairs of places for the next order's two events. Half of the ways to pick two places have the pickup first. So order i multiplies the count by 2i × (2i − 1) / 2.

## Questions that lead there

1. Show `question`. Why is the second list not valid?
2. With one order there is one valid list. How could you make lists for two orders out of it?
3. Show `every-list`, then step through it. What does one cell of the grid stand for? Why are the dotted cells ruled out?
4. Take the second order out of any of the six lists. What is left? What does that say about missing a list, or building one twice?
5. How many lists would ten orders need? Do we need the lists themselves?
6. When a third order joins, does it matter which of the six lists it joins? What does matter?
7. How many places does a list have once order i is in it? How many ways are there to pick two of them with the pickup first?
8. Show `multiply`, then step through it. Where does each factor come from, and why do we multiply?
9. How large can the running count get before you take the remainder?

## Traps

- **Counting both orders of a pair.** Ask: "Does your factor also count lists where the delivery is first?" Let them run `example-4`, where that gives 24.
- **Putting the new order only at the end.** Ask: "Can the new pickup come before events that are already there?" Let them run `example-4`, where that gives 1.
- **Dividing after the remainder.** Ask: "Does a remainder still divide exactly?" Let them run `seven-orders`.
- **Overflow.** Ask: "What is the largest product in your loop, and what type holds it?" Let them run `eight-orders`.

## Prerequisites

- Counting choices: when each of A things can be followed by any of B things, there are A × B results.
- Taking a remainder after each multiplication.
