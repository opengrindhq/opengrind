## Pattern

Give every item a key you can compute, then sort by it. Remember the key once it is computed, because other items share the same work.

## Key insight

The power of a number is one more than the power of the number after it in its chain. So a number's power is ready as soon as any number in its chain has been measured, and the chains overlap.

## Questions that lead there

1. Work out the powers of 1 to 4. Which numbers tie?
2. When two numbers tie, what does the statement say about their order?
3. What is the power of a number whose next number you already know?
4. Where in the chain do you have to stop walking?
5. After you sort, which entry is the answer, and what is its index?
6. Could a number's chain be measured again later by a different start? What would you save?

## Traps

- **Putting the larger value first on a tie.** Ask: "Two numbers share a power. Which one comes first?" Let them run `ties-by-value`.
- **Counting only some steps.** Ask: "Does halving a number count as a step?" Let them run `odd-steps-trap`.
- **Off-by-one on the position.** Ask whether the list starts at position 0 or 1. Let them run `tiny-pair`, where the second entry is the answer.

## Prerequisites

- Sorting with a key, and sorting by a pair of keys.
- Recognising repeated sub-results, and where to store them.
