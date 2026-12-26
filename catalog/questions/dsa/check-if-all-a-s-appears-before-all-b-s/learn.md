## Pattern

One pass over the word that keeps a single fact about the letters read so far.

## Key insight

An a is out of order when any b is in front of it. Which b, and how many, doesn't matter, so one flag is enough.

## Questions that lead there

1. Show `question`. What would have to change in this word to make it out of order?
2. How would you check the rule with no cleverness at all? Show `every-pair`, then step through it.
3. Why can that check stop at one pair out of order, but not at one pair in order?
4. How many pairs are there for 100 letters?
5. Take one a. What does it need to know about the letters in front of it? Does it matter which of them is a b?
6. Can a b ever be the later letter of a pair out of order?
7. So what is the one fact to carry along? Show `one-flag`, then step through it. Why can a whole column be settled at once?
8. What happens when no letter breaks the order? Show `in-order-word`, then step through it.
9. What does the code return for a word of only a's, and for a word of only b's?

## Traps

- **Only looking at the ends.** Ask: "What if a b sits in the middle, with an a after it?" Let them run `ends-look-right`.
- **Counting on a b being there.** Ask what the search returns when there is no b at all. Let them run `all-a`.
- **Setting the flag on the wrong letter.** Setting it on an a and failing on a b rejects a word that is in order. Let them run `a-then-b`.
- **Rejecting any word that starts with b.** Ask whether a word of only b's breaks the rule. Let them run `all-b`.

## Prerequisites

- Reading a word one letter at a time.
- Keeping one flag while you read.
