## Pattern

Backtracking: make a choice, carry on with what is left, then undo the choice and try the next one.

## Key insight

A piece taken now is not allowed later, so a choice near the front decides what the end may use. No rule can pick the right one in advance. So try every first piece, keep a set of the pieces in use, and take each piece out again once its branch is done.

## Questions that lead there

1. Show `question`. Can every piece be a single letter here? What stops it?
2. More pieces means shorter pieces. What simple rule would you try first?
3. Show `shortest-first`, then step through it. Why can't the last letter be placed?
4. Which earlier piece would you change, and could you have known that when you took it?
5. If no single rule is safe, how many different first pieces are there to try?
6. Once the first piece is taken, what question is left? What must it know besides its own letters?
7. Show `every-cut`, then step through it. When one branch ends, what has to change before the next piece is tried?
8. In that picture, how can you tell that no way was missed?
9. How many ways are there to cut 16 letters? Is trying them all affordable?

## Traps

- **Taking the shortest unused piece each time.** Ask what is left for the last letter. Let them run `greedy-trap`.
- **Leaving a piece in the set after its branch.** Later branches then skip a piece nobody holds. Let them run `greedy-trap`: it returns 2, and the answer is 3.
- **Only keeping neighbouring pieces different.** Ask whether the same piece may come back two places later. Let them run `abab`.
- **Counting the different letters.** A longer piece can be new even when all its letters are used. Let them run `distinct-letters-trap`.

## Prerequisites

- Recursion over a string, where each call works on a shorter rest.
- A set, to check quickly whether a piece is in use.
