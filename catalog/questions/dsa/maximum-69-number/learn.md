## Pattern

Greedy: make the one change that adds the most, if any change adds at all.

## Key insight

A six becoming a nine adds 3 times what its place is worth. A nine becoming a six takes away. Places are worth more the further left they are, so the leftmost six is the one to change.

## Questions that lead there

1. Show `question`. What are you allowed to do to this number, and what must you return?
2. How many different changes are there for a number with four digits?
3. How would you find the best one with no cleverness at all? Show `every-change`, then step through it.
4. Which changes made the number smaller, and what did they have in common?
5. Two changes made it bigger. Why was one of them better than the other?
6. How much does a six becoming a nine add in the ones place? In the tens place? Show `place-worth`, one stage at a time.
7. So which six do you change when there are several, and how do you find it in one pass? Show `scan`, then step through it.
8. Why can the scan stop there without reading the rest?
9. What should happen when there is no six? Try the number 9, then 999.

## Traps

- **Changing the last six.** Ask: "Which six adds the most to the number?" Let them run `rightmost-trap`.
- **Changing every six.** Ask: "How many digits may you change?" Let them run `flip-all-trap`.
- **Looking only at the first digit.** Ask: "The first digit is a nine. Is there nothing left to improve?" Let them run `one-six-inside`.
- **Leaving out the number itself when trying every change.** Ask: "What if every change makes it smaller?" Let them run `all-nines`.

## Prerequisites

- Place value: what a digit is worth in the ones, tens and hundreds place.
- Turning a number into its digits and back.
