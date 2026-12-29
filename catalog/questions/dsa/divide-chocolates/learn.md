## Pattern

Binary search on the answer: guess a target for the smallest piece, check it with one greedy pass, and rule out every target on one side of it.

## Key insight

If a target works, every lower target works too, because the same pieces still reach it. So the targets split once, into those that work and those that are too high, and one count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Make the one cut anywhere you like. How sweet is your least sweet piece?
2. How many places are there for one cut here? What happens with 30 chunks and 9 cuts?
3. Turn it round. Suppose every piece must reach a sum of 3. How would you cut 3, 2, 2, 4, 2 to get as many pieces as you can?
4. Show `count-pieces`, then step through it. When does a piece close?
5. Why does adding one more chunk to a piece that already reached the target never help?
6. What happens to the chunks left over at the end? What if the count gives more pieces than you need?
7. Which target surely works, whatever the cuts? Show `try-each`, then step through it.
8. Look at the number of pieces for each target. Why does it never go up?
9. Target 6 makes too few pieces. What do you know about 7, without checking it?
10. So which target would you check first? Show `halve-targets`, then step through it.
11. When `mid` works, why does `lo` move onto `mid` and not past it?
12. With two targets left, which one must `mid` be, so that the range always shrinks?

## Traps

- **Asking for k pieces.** Ask: "How many pieces does one cut make?" Let them run `short-by-one-trap`, where the answer is 1 and this mistake returns 6.
- **Counting the leftover chunks as a piece.** Ask: "Did that last piece reach the target?" Let them run `leftover-trap`, where the answer is 2 and this mistake returns 3.
- **Asking the count for exactly k + 1 pieces.** Ask what to do with a spare piece. Let them run `increasing`, where the first count that makes too many sends the search the wrong way.
- **Sharing the total evenly.** Ask: "Can a cut always fall where the even share needs it?" Let them run `skewed-tail`, where the even share is 28 and the answer is 7.
- **Setting the top of the range to the biggest chunk.** Ask: "Can the answer be more than one chunk?" Let them run `example-1`, where the answer 5 is above every chunk.
- **Rounding the middle down.** Ask what the middle is when the range holds two targets. Let them run `example-1`, where the loop never ends.

## Prerequisites

- A running sum over an array.
- Binary search on a sorted list.
