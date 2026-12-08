## Pattern

Every piece of a string that reads the same both ways has a middle. Count from the middles outward instead of checking each piece from scratch.

## Key insight

A palindrome is a palindrome inside, with one more matching pair around it. So once a middle matches, each extra step outward only needs one comparison, and a mismatch ends that middle's run for good.

## Questions that lead there

1. How many pieces are there in a string of n letters, and how long does each check take?
2. What does a palindrome look like from the inside, and where is its middle?
3. Can a palindrome have an even length? Where is its middle then?
4. If a piece is a palindrome and the letters on both sides match, is the bigger piece a palindrome?
5. From one middle, how many comparisons does the growing take, and how many pieces does it count?
6. Does a piece that reads the same at two places count once or twice?

## Traps

- **Even lengths.** Ask where the middle of a palindrome with an even number of letters sits. Let them run `double-letter-pair`.
- **Repeats.** Ask whether the same palindrome at two places is one piece or two. Let them run `same-letters`.

## Prerequisites

- Comparing characters by index, and walking two indices in opposite or outward directions.
- Counting over nested loops, and the cost of each.
