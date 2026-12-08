## Pattern

Two ends. The best answer is always found by looking outward from one of the two end houses.

## Key insight

The widest pair with different colours reaches an end of the row. Suppose a pair in the middle differs. Then one of the ends differs from one of its houses, and that pair is at least as far apart as the middle pair.

## Questions that lead there

1. What is the widest pair you can make? What do you know if its colours differ?
2. If the two ends match, what can you say about the first house and the rest of the row?
3. Take one house in the middle that differs from something. Can you make a pair with an end that is at least as far apart?
4. So which houses do you need to measure from?

## Traps

- **Stopping at the ends when they match.** Ask: "The ends match. Is there another house far from one of them?" Let them run `lone-middle-house`.
- **Measuring from the first house only.** Ask: "Could a pair that leaves out house 0 be further?" Let them run `far-from-first`.

## Prerequisites

- Indexes and distances in a list.
- Scanning from both ends.
