## Pattern

Two pointers at opposite ends of a sorted list. Each step settles one square for good, and the answer is filled from its last slot.

## Key insight

A square depends only on the distance from zero. In a sorted list, the numbers only get farther from zero toward either end. So the largest square still waiting is always at one of the two ends.

## Questions that lead there

1. Show `question`. What does squaring do to a negative number?
2. What is the simplest way to get the squares in order? Show `square-all`, then step through it.
3. Look at the columns just before the sort. What shape do they make, and why?
4. So where can the largest square be? Can it ever be strictly larger than both ends and sit between them?
5. Where can the smallest square be? What happens if we fill the answer from the front? Show `from-front`, then step through it.
6. If the ends can only tell us the largest square, which slot of the answer should we fill first?
7. After that square is placed and its end moves inward, what is still true of the numbers left? Show `from-back`, then step through it.
8. What if the two end squares are equal? Which one goes first?
9. What happens when `left` and `right` meet on the last number?

## Traps

- **Filling from the front with the smaller end.** Ask which number has the smallest square, and whether it has to be at an end. Let them run `smaller-end-trap`.
- **Returning the squares unsorted.** Ask whether the squares stay in order after squaring. Let them run `sort-trap`.
- **Comparing the numbers, not their squares.** Ask which of -3 and 2 has the larger square. Let them run `sort-trap`.
- **Stopping when the two positions meet.** Ask how many squares have been placed by then. Let them run `one-negative`.

## Prerequisites

- Lists and indexes.
- Multiplying negative numbers.
