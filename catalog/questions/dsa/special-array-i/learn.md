## Pattern

Check each neighbouring pair in one pass, and stop at the first pair that breaks the rule.

## Key insight

Two whole numbers have different parity exactly when their sum is odd. So the array is special when every neighbouring pair has an odd sum. Each pair can be decided on its own, so the rest of the array never needs to be counted.

## Questions that lead there

1. What does the rule say about two numbers that sit side by side?
2. Does the rule say anything about numbers that are not next to each other?
3. How would you tell whether two numbers are both even or both odd, using one arithmetic step?
4. Where should the first pair to check be, and where does the last pair end?
5. What does a single number leave you to check?

## Traps

- **Assuming the first number is even.** Ask what happens when the array starts with an odd number. Let them run `odd-start-trap`.
- **Checking only the first pair.** Ask whether the rule is about one pair or every pair. Let them run `late-break-trap`.
- **Single numbers.** A one-number array has no pairs. Let them run `single-even`, and check that the loop does not read past the end.

## Prerequisites

- Even and odd numbers, and the remainder when dividing by two.
- A loop over neighbouring positions.
