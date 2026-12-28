## Pattern

Greedy by counts: price each letter by how many copies it has, always buy the cheapest, then sort what was bought.

## Key insight

The penalty depends only on how many copies of each letter the string ends up with. So choose the letters first, by lowest count, and choose their order second, by sorting.

## Questions that lead there

1. Show `question`. Where do the two costs of 1 come from? Which fillings of the marks would cost less?
2. How would you find the best string with no cleverness at all? How many strings is that for five question marks?
3. Show `same-letters`. What happened to the penalty when the b moved? What does the penalty depend on, then?
4. A letter has three copies already. What does one more cost? Does it matter where you put it?
5. So for one question mark, which letter would you take? What if several letters tie?
6. Show `pick`, then step through it. Before the last step, ask: x, y and z have all been used. What now, and why not an a?
7. Could a cheap pick now force a dearer one later? What happens to a letter's price each time you pick it?
8. The picks are x, y, z, b. Which one should the first question mark get? Show `fill`, then step through it.
9. How long does it take to find the smallest of 26 counts? Which part of the work grows fastest with the string?

## Traps

- **Writing each pick straight into its mark.** The penalty is right, but the string can be larger than it needs to be. Ask whether the picks always come out in alphabetical order. Let them run `alphabet-run`, or the shorter `example-4`.
- **Counting only the letters that were there at the start.** Each pick is a new copy and raises that letter's price. Let them run `example-1`: both marks get an a.
- **Taking the last letter on a tie.** The penalty is the same, so only the order of the alphabet decides. Let them run `single-question-mark`: it gives z.
- **Sorting the whole string.** Only the question marks may change. Let them run `marks-between-letters`, where the fixed letters have to stay in place.

## Prerequisites

- Counting letters in an array of 26 counts.
- Comparing two strings from the left, letter by letter.
- A min-heap helps, but a scan of the 26 counts is enough.
