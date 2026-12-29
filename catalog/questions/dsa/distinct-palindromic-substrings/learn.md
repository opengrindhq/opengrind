## Pattern

Expand from centers, with a set. Every palindrome has one center, a letter or the gap between two letters. Grow outward from each one, and let a set drop the repeats.

## Key insight

Add the same letter at both ends of a palindrome and you get a longer palindrome. So each matching pair out from a center gives one more, for one comparison. The first pair that differs ends that center for good.

## Questions that lead there

1. Show `question`. Which pieces of `aaba` read the same both ways? How many times does `a` appear, and how many times is it listed?
2. How would you check one piece? How many pieces does a string of n letters have?
3. Show `every-piece` and step through it. Each cell is one piece, its row the start and its column the end. Why is the `a` at 1 blue and not green?
4. At the piece from 0 to 3, the walk stops at 1 and 2. Which other piece makes that same comparison?
5. You know a piece is a palindrome, and the letters on both sides of it match. What do you know about the wider piece?
6. Where is the middle of `aba`? Where is the middle of `aa`? So how many centers does a string of n letters have?
7. Show `centers` and step through it. Before each step, ask which cells this center can reach and where it will stop. Why is `aaba` crossed out without a check?
8. The set found `b` before `aba`. What is left to do before returning it?
9. How many comparisons does this take? What does putting each palindrome in the set cost on top?

## Traps

- **Only letters as centers.** Ask where the middle of a palindrome with an even number of letters sits. Let them run `double-letter`.
- **A list in place of a set.** Ask what happens when the same palindrome sits at two places. Let them run `all-same`.
- **Ordering by length.** Ask which comes first in a dictionary, a long word starting with a or a short one starting with k. Let them run `kayak-word`.
- **No check at the left end.** Ask what index -1 reads in Python once growing goes past the start. Let them run `lopsided-run`.

## Prerequisites

- Reading letters by index, and cutting a piece out of a string.
- What a set does with something it already holds.
- Counting the steps of nested loops.
