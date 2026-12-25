## Pattern

Dynamic programming on the last letter: count the strings that end in each vowel, one letter longer at a time.

## Key insight

What may follow a string depends only on its last letter. So the strings that end in a vowel, one letter longer, are all the shorter ones that end in that vowel or an earlier one. Five counts and one total carried across them are enough.

## Questions that lead there

1. Show `question`. What makes a string in order, and is a repeated letter allowed?
2. How would you build only the strings in order, one letter at a time? Show `by-first`, then step through it.
3. How much work is that when `n` is 50, and what do we do with each string once it is built?
4. Take `au` and `eu`. Which letters can follow each one? What does that say about the first letter?
5. Show `by-last`, then step through it. Which one-letter strings can take an `i`? What does the next column add to that?
6. If you only know how many strings end in each vowel, can you still get the next length?
7. Show `totals`, then step through it. Which two numbers make each new count?
8. How do you get the answer from the last row, and how many rows do you fill?

## Traps

- **Adding up counts already written over.** Ask: "Is the number you're reading from the old length or the new one?" Let them run `example-1`.
- **One pass too many.** The five starting counts are already length 1. Let them run `one-letter`.
- **Allowing only the same vowel or the next one.** Ask whether the last vowel can come right after the first one. Let them run `two-letters`.
- **Working out a formula with floats.** Ask: "Is that exactly a whole number, or only close to one?" Let them run `six-letters`.

## Prerequisites

- Loops over a small list.
- A running total.
- Recursion, for building every string.
