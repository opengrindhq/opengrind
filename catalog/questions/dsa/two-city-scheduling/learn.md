## Pattern

Greedy by difference: start from a plan that is easy to price, then make the cheapest changes that meet the rule.

## Key insight

Start with everyone in city B. Moving one candidate to city A changes the total by their fare to A minus their fare to B, whoever else moves. So the n cheapest moves are the best choice, and no swap can lower the total.

## Questions that lead there

1. Show `question`. If each city could take any number of people, where would each candidate go?
2. Each city must get exactly half. How would you find the lowest total with no cleverness at all? Show `every-split`, then step through it.
3. How fast does the number of splits grow? Could you check them all for 100 candidates?
4. What if each candidate takes their cheaper city while it has room? Show `city-fills-up`, then step through it. Who should have had the places in A?
5. Suppose everyone starts in city B. What does the total change by when one candidate moves to A? Show `price-of-a-move`, then step through it.
6. Does that change depend on who else moves?
7. So which n moves should you make, and how do you find them? Show `cheapest-moves`, then step through it.
8. The last move there makes the total go up. Why make it?
9. Swap a move you made for one you left out. Can the total go down?

## Traps

- **Each candidate takes their cheaper city.** Ask what happens when that city is full. Let them run `cheap-first-trap`.
- **Sorting by the fare to A.** Ask whether the lowest fare to A is always the cheapest move. Let them run `lowest-a-trap`.
- **Moving only while it saves money.** Ask how many candidates city A must get. Let them run `example-4`, where the third move adds 1.

## Prerequisites

- Sorting a list of numbers and adding up its smallest values.
- Negative differences: a change below zero lowers the total.
