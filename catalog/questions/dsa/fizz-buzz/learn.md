## Pattern

One pass over a range of numbers, with a remainder check for each rule.

## Key insight

Some numbers fit two rules at once. Either ask both questions separately and join the words, or stop at the first yes and ask about 15 before 3 and 5.

## Questions that lead there

1. Show `question`. Why does 6 get a word, and why does 4 stay a number?
2. How can code tell that a number is a multiple of 3?
3. Which is the first number that is a multiple of both 3 and 5? What should its entry be?
4. Suppose you ask about 3 and about 5 separately, for every number. How would you turn the two answers into one label? Show `join-words`, then step through it.
5. What does an empty label tell you, and what goes in the list then?
6. Now write it as one chain that stops at the first yes. If 3 is asked first, what does 15 get?
7. So which question has to come first? Show `first-yes`, then step through it.
8. When a number says yes to 3 in that chain, how do you know it isn't also a multiple of 5?
9. How many checks does each number need, and how does the total grow with n?

## Traps

- **Asking about 3 before 15 in a chain.** Ask what 15 answers to the first question, and what happens after a yes. Let them run `fifteen-trap`.
- **Joining the words with `else if`.** Ask whether the check for 5 still runs once 3 has said yes. Let them run `fifteen-trap`.
- **Starting at 0.** Ask what the first entry should be. Let them run `one`.
- **Leaving a plain number as a number.** Ask what type every entry must have. Let them run `example-3`.

## Prerequisites

- Remainders, and what a remainder of 0 means.
- A loop that adds to a list in order.
