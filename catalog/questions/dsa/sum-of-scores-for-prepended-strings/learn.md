## Pattern

String matching with the Z-function: one score per position says how much of the string's front matches there.

## Key insight

A match is a copy of the front of the string. So a position inside it has a twin in the front, whose score is already known. Copy that score, but only as far as the match reaches, and read on from there.

## Questions that lead there

1. Show `question`. Which letters does each new string have, and what is its score?
2. How would you find every score with no cleverness? Show `every-tail`, then step through it.
3. Look down the columns. How often is the same letter read?
4. Say the four letters from position 4 match the front. What do you know about those letters without reading them again?
5. Take position 5, inside that match. Which earlier position has the same letters after it? Show `twin` up to the pair.
6. The twin's score is known. What is the score at position 5, and why? Show the last part of `twin`.
7. Now keep the match that reaches furthest right, and call it the box. What if the twin's match reaches the end of the box? Which letters are sure, and where do you start reading?
8. Show `fill`, then step through it. Why can no column turn green twice?
9. What goes wrong if you copy the twin's whole score every time? Show `copied-too-far`.

## Traps

- **Copying the twin's score whole.** Ask: "How many letters of the box are left?" Let them run `triple-a-trap`, where the total comes out one too high.
- **Stopping at the copied score.** When the known letters fill the rest of the box, the match may go on. Let them run `example-4`, where one letter is known at position 4 and the score grows to 4.
- **Leaving out the whole string.** The last string built is s itself, and it scores its full length. Let them run `one-letter`, where leaving it out gives 0.
- **Adding in a 32-bit integer.** Ask: "What is the total for 100,000 equal letters?" Let them run `all-a-max`, where it passes 5 billion.
- **Reading every tail from the start.** It is right but slow. Ask how many letters it reads on `all-a-max`.

## Prerequisites

- Reading a string by position, and what a prefix and a suffix are.
- Comparing two strings letter by letter.
- Big-O for two nested loops.
