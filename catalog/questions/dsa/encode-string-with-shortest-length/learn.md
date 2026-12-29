## Pattern

Interval dynamic programming. Find the shortest form of every piece of the string, and build each one from smaller pieces inside it.

## Key insight

A piece can be written in only three ways: plain letters, two sides joined, or one part repeated. The sides and the part are smaller pieces, so their answers can be found first and reused.

## Questions that lead there

1. Show `question`. How many characters does a repeat add besides the part itself? When is it worth it?
2. Show `two-ways` with only the string. Does the whole string repeat? Then show the repeated part.
3. What should go inside the brackets? Step on through `two-ways`. Why is that the same question again?
4. So in how many ways can a piece be written? Name them all.
5. What happens if we just try them all? Show `every-cut`, then step through it. Which pieces were solved more than once?
6. How many different pieces does a string of n letters have?
7. How can we tell that a piece is one part repeated? Show `double`, then step through it.
8. Which pieces must be ready before we solve this one? In what order can we fill the table?
9. Show `pieces`, then step through it. Before each step, ask whether the piece repeats, and whether that repeat is shorter.
10. Once a short form is in the table, how do the later columns use it?

## Traps

- **Only repeating the whole string.** Ask what happens when a tail follows the repeat. Let them run `run-then-tail`.
- **Leaving the part in plain letters.** Ask whether the part inside the brackets is as short as it can be. Let them run `example-4`.
- **Taking a repeat that isn't shorter.** Ask them to count the characters, brackets included. Let them run `two-equal`.
- **Repeating a part that doesn't fill the piece.** Ask what happens to a leftover letter at the end. Let them run `period-no-fit`.
- **Recursing without saving answers.** It is correct, but far too slow for a long string. Let them run `max-random`.

## Prerequisites

- Two-dimensional tables, filled in an order that makes every cell ready before it is read.
- Recursion that tries every choice.
- Searching for one string inside another.
