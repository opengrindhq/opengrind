## Pattern

Number the nodes of a tree level by level, then climb from a node to the top by halving its number. It is the same as reading a number in binary.

## Key insight

Count an empty start as place 1. The entry at place `p` makes places `2p`, by adding a 4, and `2p + 1`, by adding a 7. So the place `k + 1` alone gives every digit, from last to first.

## Questions that lead there

1. Show `question`. What are the next two lucky numbers after 47?
2. You have a lucky number. How can you make longer ones from it?
3. In what order should you do that, so the list needs no sort? Show `grow`, then step through it.
4. How long would that list be for a `k` of a billion?
5. Go back through `grow`. Which places did place 3 fill? And place 5? What is the rule for place `p`?
6. So if I only tell you a place is odd, what do you know about its number?
7. How do you get from place 11 to the place that made it?
8. What does that let you do, starting from place `k + 1`? Show `climb`, then step through it.
9. Which digit did we find first? What must the code do at the end?
10. What do you get if you write `k + 1` in binary and compare it with the answer?

## Traps

- **Going one length too far.** Ask: "There are two one-digit lucky numbers. How long is the second one?" Let them run `second-lucky`.
- **Forgetting the empty start.** Ask which place holds the first lucky number, and where the climb should begin. Let them run `example-1`.
- **Leaving the digits in the order found.** Ask which digit the first step reads. Let them run `example-2`, where the two digits differ.

## Prerequisites

- Odd and even numbers, and halving with rounding down.
- Building a string or a list one item at a time.
