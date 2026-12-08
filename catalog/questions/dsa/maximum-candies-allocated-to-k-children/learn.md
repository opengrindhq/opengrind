## Pattern

Binary search on the answer: guess a value, check it with a count, and halve the range of guesses.

## Key insight

The check is monotonic. If each child can get x candies, each child can get any smaller amount. So the good guesses form a run from 1 up to some largest value, and binary search finds where the run ends. Each check counts the children all the piles can feed together, by taking pile divided by x from each pile.

## Questions that lead there

1. Suppose you already knew each child gets 3 candies. How would you check that all children can be served?
2. Does a pile have to feed only one child? What does splitting a pile change in your count?
3. If x candies per child is possible, is x minus 1 possible too?
4. So what does that tell you about the set of possible answers, and how could you find its largest member quickly?

## Traps

- **Dividing the total by k.** Ask what happens to the leftover candy in each pile. Let them run `wasted-rest-trap`.
- **Counting piles without splitting them.** Ask whether one pile can feed more than one child. Let them run `must-split-trap`.
- **Looking at one pile at a time.** Ask what the other piles can add. Let them run `three-piles-six`.
- **Counting shares in a 32-bit integer.** Ask how many shares a tiny size gives across 100,000 big piles. Let them run `overflow-total`.

## Prerequisites

- Binary search on a sorted range, including how to avoid an infinite loop when the bounds are next to each other.
- Integer division and why it rounds down.
- Keeping counts in a 64-bit integer when the sums can get large.
