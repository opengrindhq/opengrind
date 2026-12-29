## Pattern

Work out the best answer for each ending of the string, from the shortest ending to the longest. This is dynamic programming. A trie, one tree of letters for all the words, finds the words that start at each position.

## Key insight

A split is a first word followed by a split of the rest. So each position needs only two saved numbers: the lowest cost from there to the end, and how many splits reach it. One walk down the tree finds every possible first word.

## Questions that lead there

1. Show `question`. Can you find one way to split this string? What does it cost?
2. Would you take the cheapest word that starts here each time? Show `cheapest`, then step through it. What did the first word leave behind?
3. If a word's own cost isn't enough to choose it, what else do you need to know?
4. Show `tries`, then step through it. What do the two numbers in each box mean?
5. What do the two orange boxes have in common? Does the best way to split the rest depend on the words before it?
6. If you save one answer per position, in which order can you fill them so that every rest is ready?
7. What are the cost and the count at the very end of the string, and why is the count not zero?
8. At one position, how would you find every word that starts there? What is wasted if you test the words one by one?
9. Show `build`, then step through it. What do `cat` and `cats` share? How do you know that `ca` is a word too?
10. Show `walk`, then step through it. What happens to the count when a total is lower, when it ties, and when it is higher?
11. At position 0 the cheapest word is no use. Why?
12. How many letters can one walk read, and what does the whole run cost?

## Traps

- **Taking the cheapest word first.** Ask: "What does the rest cost after that word?" Let them run `greedy-trap`.
- **Stopping at the first word that ends.** A longer word may lie further down the same path. Ask what `ab` would have given. Let them run `greedy-trap`.
- **Adding 1 for a tie.** Ask: "In how many cheapest ways can the rest be split?" Let them run `prefix-ties`.
- **Keeping the old count when a lower total is found.** Those splits are no longer the cheapest. Let them run `all-equal-costs`.
- **Counting splits that cost more.** Let them run `cheap-long-trap`.
- **Returning infinity when nothing fits.** Ask what the box at position 0 holds then. Let them run `late-gap`.

## Prerequisites

- Positions in a string, and what is left after taking a word from the front.
- A map from a letter to the next node.
- A function that calls itself on a smaller part of its input.
