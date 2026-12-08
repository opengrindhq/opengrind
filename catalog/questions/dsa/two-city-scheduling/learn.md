## Pattern

Choose a starting arrangement that is easy to price, then make the smallest changes needed to meet the rule.

## Key insight

Start with everyone in city B. Moving one candidate to city A changes the total by the same amount no matter who else moves. So the cheapest set of moves is just the n moves with the smallest extra cost, and no swap can do better.

## Questions that lead there

1. If you ignore the head count, where does each candidate go? What breaks?
2. Suppose everyone is in city B. What does one move cost you, and does that depend on the other moves?
3. Which moves should you make first, and how do you find them?
4. Why can't a later swap make the choice better?
5. What do you need to sort, and what do you add up at the end?

## Traps

- **Each candidate takes their cheaper city.** Ask what happens when that city is full. Let them run `cheap-first-trap`.
- **Sorting by city A's fare.** Ask whether the cheapest A fare is the cheapest move. Let them run `lowest-a-trap`.
- **Equal fares.** When fares repeat, the ties still have to fill both cities. Let them run `duplicates-mixed`.

## Prerequisites

- Sorting a list of numbers and reading its smallest values.
- Why a local choice can be safe when it doesn't change the choices left for later steps.
