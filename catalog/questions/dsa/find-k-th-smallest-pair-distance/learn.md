## Pattern

Search for the answer value itself, and check each guess with a quick count instead of building the list.

## Key insight

Whether a guess is high enough is a yes-or-no question, and a bigger guess can only add pairs. So the smallest guess with enough pairs is the answer. Once the values are in order, the count for any guess is one pass with a window that only moves forward.

## Questions that lead there

1. How many pairs are there for 10,000 numbers, and does the brute force need to write every gap down?
2. If you have a guess, what would you need to count to decide whether it's high enough?
3. If the guess is too high, what about bigger guesses? If it's too low, what about smaller ones?
4. Why does sorting the values make the count easy to do in one pass?
5. When the right end moves forward, which left ends can still pair with it?
6. How many guesses does the search need between 0 and the widest gap?

## Traps

- **Forgetting that equal values are a pair.** Ask what gap two equal numbers have. Let them run `trap-equal-pair`.
- **Only checking neighbours after sorting.** Ask whether the k-th gap must come from two values that sit next to each other. Let them run `trap-adjacent`.
- **Searching only from one.** Ask whether zero can ever be an answer. Let them run `trap-equal-pair` again to see the same case from the other side.

## Prerequisites

- Binary search on a sorted range.
- Two pointers moving forward along a sorted list.
- Counting pairs without listing them.
