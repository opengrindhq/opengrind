## Pattern

Count how many times each value appears, then ask one question about all the counts together: their greatest common divisor.

## Key insight

A group size works only when it divides every count. The biggest size that divides them all settles the question: if it is at least 2 it works, and if it is 1 nothing does. Cutting the bigger count by the smaller and keeping the leftover finds it, because the smaller pair shares exactly the same sizes.

## Questions that lead there

1. Show `question`. Does the order of the cards matter? What do you need to know about each number?
2. A number has 6 cards. Which group sizes use all of them?
3. Another number has 9 cards. Which sizes work for both?
4. How would you find a size with no cleverness at all? Show `every-size`, then step through it.
5. When a deck has no size that works, how many sizes does that try?
6. If you knew the biggest size that divides every count, what would it tell you? What if it is 1?
7. Show `cut-down` and step to where 6 is cut off 9. A size divides both 9 and 6. Must it divide the 3 left over?
8. And if a size divides 6 and 3, does it divide 9? So what can you do with the pair 9 and 6?
9. Step to the end. When nothing is left over, which number is the answer for the pair?
10. Can two counts both be at least 2 and still share no size? Show `only-ones`, then step through it.
11. What would you do with a third count?

## Traps

- **Assuming pairs.** Ask: "Must every group be two cards?" Let them run `three-of-each`.
- **Only checking that the smallest count is at least 2.** Ask whether two counts that are big enough always share a size. Let them run `uneven-counts`.
- **Using the smallest count as the group size.** Ask whether a smaller size could work when that one doesn't. Let them run `example-4`.
- **Allowing groups of one card.** Ask what a deck of one card should give. Let them run `lone-card`.

## Prerequisites

- Counting values with a hash map.
- Division with a remainder.
