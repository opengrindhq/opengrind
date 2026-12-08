## Pattern

Searching a sorted list for a boundary, not for an exact match. The answer is the first position where a condition flips.

## Key insight

In a sorted list, one check at any position tells you which side the answer is on. Use that to throw away half of the positions that could still be the answer, every time.

## Questions that lead there

1. What is the answer when the target is bigger than every value?
2. What is the answer when the target is smaller than every value?
3. If you check one position and its value is smaller than the target, where can the answer be?
4. What happens to the range of possible positions after that check?
5. When can you stop checking?

## Traps

- **Stopping one short of the end.** Ask: "Where does the answer go when the target is bigger than everything?" Let them run `past-the-end`.
- **Returning -1 for a missing target.** Ask what the question asks for when the target is not in the list. Let them run `fits-between`.
- **Forgetting the front.** Ask: "Where does the answer go when the target is smaller than everything?" Let them run `below-all`.

## Prerequisites

- Arrays and indexing.
- Reasoning about a sorted list: which side of a value a target lies on.
