## Pattern

Counting with a product of independent choices, where one part has a cap.

## Key insight

The registration number is a product of independent parts. The only link is that districts need distinct codes, so the district part is the smaller of the district count and the number of two-digit codes.

## Questions that lead there

1. If the districts had no limit, how many registration numbers could one district issue?
2. Which parts of the number depend on other parts?
3. How many two-digit codes can the allowed digits make?
4. What happens when there are more districts than codes?
5. So what should the district part be?

## Traps

- **Forgetting the cap.** Ask what happens when there are more districts than codes. Let them run `cap-trap`.
- **Counting codes as digits.** Ask how many two-digit strings three digits can form. Let them run `code-count-trap`.

## Prerequisites

- The multiplication principle for independent choices.
- Counting with repeated digits and repeated letters.
