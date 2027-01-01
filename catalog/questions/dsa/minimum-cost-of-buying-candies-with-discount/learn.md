## Pattern

Greedy after sorting: order the candies from highest to lowest price, then pay, pay, free, all the way down.

## Key insight

Each free candy needs two paid ones of its own that cost at least as much. So, counted from the most expensive end, at most one candy in three can be free. Making every third one free gets the most out of each free place.

## Questions that lead there

1. Show `question`. Which of these four candies could be free, and which could not?
2. The candies' prices add up to the same sum in every plan. So what does paying the least really mean?
3. You want an expensive candy free. What must you have paid for first?
4. So which two candies would you pay for first, and which one would you take free? Show `scan`, then step through the first deal.
5. What do you do with the candies left? Step through the rest of `scan`.
6. Look at the row at the bottom. What order did the candies come out in? What could replace all those scans?
7. Show `thirds` at its start. Among the first three candies here, how many can be free? Among the first six?
8. Step through `thirds`. Why can't any plan's first free candy cost more than the third one here?
9. What happens to the candies at the end that don't make a full three?
10. What if you never changed the order of the list? Show `near-miss`, then step through it. Was any deal unfair? So why is the total too high?

## Traps

- **Dealing in threes in the order given.** Ask: "Who decides which candies go together?" Let them run `mixed-seven`.
- **Making the cheapest candies free.** Ask: "Could a more expensive one have been free instead?" Let them run `example-1`.
- **Making the first of each three free.** Ask: "Do the two you pay for cost at least as much as it?" Let them run `top-free-trap`.
- **Sorting from lowest to highest and taking every third free.** Ask: "Which candy of each three is free now?" Let them run `rising-six`.

## Prerequisites

- Sorting a list of numbers in either direction.
- Using the remainder of a position to find every third item.
- Saying why a greedy choice is safe, at least informally.
