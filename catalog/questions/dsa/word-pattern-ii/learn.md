## Pattern

Backtracking: give a new letter a piece, go on, and take the piece back at a dead end.

## Key insight

Only a new letter has a choice. A letter that already has a piece must use it again, so it checks the choices made before it. No piece may belong to two letters.

## Questions that lead there

1. Show `question`. What do the braces say about the two letters?
2. How could you find the pieces with no cleverness at all? How many ways are there to cut the string?
3. Say the first two pieces already break a rule. What does that tell you about every cut that starts with them?
4. Show `search` at the start. Which pieces could the first letter stand for?
5. The next letter is new too. Which piece can it not take, and why?
6. The third letter is `a` again. How many choices does it have? Step to the first dead end.
7. Which letter can still change its mind there? What must be taken back first?
8. Step to where the pattern ends too early. Why is that not a yes?
9. Show `ruled-out`, then step through it. When is it safe to say no?

## Traps

- **Letting two letters share a piece.** Ask: "Your map gives each letter one piece. Who checks that nobody else holds it?" Let them run `crowded`.
- **Treating every letter as one character.** Ask how long a piece may be. Let them run `word-pieces`.
- **Giving a repeated letter a new piece.** Ask what the second a is allowed to choose. Let them run `repeat-clash`.
- **Not taking a piece back.** Ask what the map still holds after a dead end. Let them run `example-2`.
- **Saying yes when the pattern ends.** Ask what is left of the string at that moment. Let them run `repeat-clash`.

## Prerequisites

- Recursion, and how a call returns true or false to its caller.
- Maps and sets, and removing an entry from each.
