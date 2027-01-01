## Pattern

Counting by groups: split the strings by how many of each letter they hold, count each group with two choices of places, and add.

## Key insight

Only the letter counts decide whether a string passes. Once the R and B counts are fixed, the G count is forced, and the strings with those counts are the ways to place the R's times the ways to place the B's in what is left.

## Questions that lead there

1. Show `question`. What do you check to decide whether one string counts?
2. How would you get the answer with no cleverness at all? Show `every-string`, then step through it.
3. How many strings is that for 20 places?
4. Look at the three colours on the last step. What do the strings of one colour share, and what differs?
5. So which numbers decide whether a string counts? If you know how many R's and B's there are, what about G?
6. Take two R's, one B and two G's. In how many ways can the two R's pick their places? Show `one-split` up to the places for R.
7. How many places can the B take after that, and why isn't it five? Now show the rest of `one-split`.
8. Which splits keep all three minimums? Show `splits`, then step through it.
9. What is the largest number of R's worth trying? For that many R's, what is the largest number of B's?
10. Could one string be counted in two boxes?

## Traps

- **Choosing the B's places from all n.** Ask: "Can the B stand where an R already is?" Let them run `example-1`, which gives 9, not 6.
- **Forgetting G in the blue loop's upper limit.** Ask what is left for G when B may take every place R left. Let them run `green-forced`.
- **Starting the blue loop from the green minimum.** It looks right while the two minimums are equal. Let them run `ignore-green-trap`.
- **Placing the minimums, then filling freely.** Ask how many times RRBG is counted when every minimum is 1. Let them run `small-blue`.
- **Stopping a loop one short.** When the minimums fill the whole string there is one split, and a short loop never reaches it. Let them run `balanced-six`.
- **A 32-bit total.** In C++ or Java, let them run `value-limits-run`.

## Prerequisites

- Nested loops, where the inner range depends on the outer value.
- The number of ways to choose k places out of m, or the willingness to work it out on a small case.
