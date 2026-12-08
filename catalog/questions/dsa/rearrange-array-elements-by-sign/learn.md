## Pattern

Split the input by one property, then merge the parts in a fixed pattern. Each part keeps its own order, and the merge is a simple alternation.

## Key insight

The rules only care about signs, and each sign has its own order to keep. Collecting the positives and the negatives into two lists keeps each order intact. Because the counts match, taking one of each in turn gives a valid answer, and the first value taken is always a positive.

## Questions that lead there

1. Does the order between a positive and a negative value matter, or only the order within each sign?
2. If you collect the positives first, in input order, what do you know about their place in the output?
3. Why does it matter that the counts of positives and negatives are equal?
4. Which value must the output start with, and which list supplies it?
5. What would go wrong if you moved a value to a new spot by swapping it with another one?

## Traps

- **Swapping as you go.** A swap moves a value past others of its own sign and breaks their order. Let them run `order-broken-trap`.
- **Starting with the first sign seen.** The rule is that the output starts with a positive, whatever the input starts with. Let them run `starts-negative-trap`.

## Prerequisites

- Filtering a list by a condition.
- Walking two lists side by side.
