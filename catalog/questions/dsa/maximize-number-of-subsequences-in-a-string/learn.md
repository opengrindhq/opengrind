## Pattern

A running count of the first letters passed, then a greedy choice between the two best places for the added letter.

## Key insight

An added letter pairs only with the other letter. A first letter at the very start pairs with every second letter, and a second letter at the very end pairs with every first letter. So the answer is the copies already there plus the larger of the two letter counts.

## Questions that lead there

1. Show `question`. Where are the copies of the pattern in this text now?
2. How many slots are there for a new letter? How would you find the best choice with no cleverness? Show `every-slot`, then step through it.
3. Look along each row of the filled grid. Which way do the counts go for an added `a`? For an added `b`?
4. How much work is that for 100,000 letters?
5. Can adding a letter break a copy the text already had? So what can you count just once?
6. You are reading the text and reach a `b`. How many copies end there, and what must you have kept to know that? Show `count`, then step through it.
7. Every new copy uses the added letter. Which letters can a new `a` pair with, and which slot gives it the most?
8. And a new `b`? Show `two-ends`, then step through it.
9. What if the pattern is the same letter twice? Which of the two checks must come first in the loop?
10. How large can the answer get, and which integer type holds it?

## Traps

- **Adding the more common letter.** Ask: "Which letters does a new `a` pair with?" Let them run `trap-common-first`.
- **Comparing only one of the two letters.** An `a` at the start isn't always the better choice. Ask: "How many `a`'s would a `b` at the end pair with?" Let them run `typical-only-a`.
- **Letting a letter pair with itself.** This happens when the first letter is counted before the second is checked. Ask: "In `ccc`, how many earlier `c`'s does the first one have?" Let them run `example-3`.
- **A total in 32 bits.** Ask: "How many pairs do 100,000 equal letters make?" In C++ or Java, let them run `large-all-a-doubled`.

## Prerequisites

- Strings and a single pass over them.
- What a subsequence is: letters in order, with gaps allowed.
- Keeping a count while you read.
