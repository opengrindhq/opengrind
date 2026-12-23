## Pattern

Two pointers that both move forward. They compare two starting points, and one mismatch drops a whole run of starts.

## Key insight

The answer is a tail of the string. When two tails match for a while and then differ, the loser goes, and so does every start up to its losing letter. Each of those loses to the start the same distance into the other tail, on the same two letters.

## Questions that lead there

1. Show `question`. Which letter must the answer start with? Is that enough to find it?
2. How would you find it with no cleverness? Show `every-piece`, then step through it.
3. In each row, where does the best piece end? Why must it?
4. So how many pieces are worth comparing? Show `best-tail`, then step through it.
5. Take a string of 400,000 copies of one letter. How many letters does each comparison read?
6. Show `race` up to the first mismatch. Start 0 has just lost to start 1. What does that say about start 1 against start 2?
7. So where can `i` jump to? Step on through `race`.
8. What if the challenger has the smaller letter?
9. When the challenger's row runs out with no mismatch, which start wins?
10. Can either pointer ever need to move back?

## Traps

- **First copy of the largest letter.** Ask what follows that copy. Let them run `first-max-trap`.
- **Last copy of the largest letter.** Ask whether an earlier copy could hold the same letters and more. Let them run `last-max-trap`.
- **Jumping one place short.** Ask: "Which starts has this mismatch beaten? Is the start on the losing letter one of them?" Let them run `off-by-one-jump`.
- **Comparing the first letters only.** Ask what happens when two starts share their first letter. Let them run `nested-start`.
- **Both pointers on one start.** Ask what the race compares when the two starts are the same. Let them run `ascending`.

## Prerequisites

- Comparing strings letter by letter, and what the beginning of a string (a prefix) and its tail (a suffix) are.
- Two pointers that move in the same direction.
