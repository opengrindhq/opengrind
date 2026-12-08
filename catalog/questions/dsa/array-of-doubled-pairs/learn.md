## Pattern

Matching each value with another value that is exactly twice it, where a value can play both roles.

## Key insight

A first half's partner is always larger in size (zero is the one exception: it pairs with zero). So the value of smallest size left can only be a first half, and its partner is forced. Going from smallest size upward makes every choice forced, and the counts show whether there are enough partners.

## Questions that lead there

1. Pick one value. What must be paired with it? Can its partner be paired with something else?
2. If you went through the values in the order they appear, what would go wrong?
3. Which value in a chain like 3, 6, 12 is the one that has to be placed first?
4. What if a value appears several times? How many partners does it need?
5. Negative values are tricky. What is the partner of -6?

## Traps

- **Going in plain value order.** Ask: "What is the partner of the most negative value?" Let them run `negative-chains`.
- **Treating repeats as one value.** Ask what happens to the second copy of a value. Let them run `repeat-chain`.

## Prerequisites

- Counting with a map or a dictionary.
- Sorting with a custom key.
