## Pattern

Binary search on the answer. Guess a value, count the fractions at most that guess with two pointers, and let the count rule out one side.

## Key insight

The fractions at most a guess fill the first places in order. When there are exactly k of them, the largest is number k. A bigger guess never counts fewer, so a count that misses still says which side the answer is on. One count is cheap, because a value underneath that was too small for one top is too small for every later top.

## Questions that lead there

1. Show `question`. How many fractions does this list make? Which looks smallest?
2. How would you do it with no cleverness? Show `sort-all`, then step through it. How many fractions would 1,000 values make?
3. In one row of the grid, what happens to the fraction as the value underneath grows? So if one is small enough, what else is?
4. Guess that the answer is near 0.4. How many fractions are at most 0.4? Show `one-guess`, then step through it.
5. 3/7 was too big. Do you need to look at 5/7? So where does the next row start?
6. The count was 5 and we wanted 4. What did we learn about the answer?
7. Can a bigger guess ever count fewer fractions? Which guess would you try first, and next? Show `close-in`, then step through it.
8. The count at 0.3125 is exactly 4. Why is the largest fraction counted the answer?
9. What if two fractions could be equal? How would you stop the search then?

## Traps

- **Only 1 on top.** Ask: "How many fractions in this list have 1 on top?" Let them run `numerator-two-wins`.
- **Counting places from zero.** Ask: "Is the first fraction at place 0 or place 1?" Let them run `first-smallest`.
- **Trusting one guess.** Ask: "Are the fractions evenly spread between 0 and 1?" Let them run `example-4` with one guess at k divided by the number of fractions: it returns 1/3.
- **Stopping after too few rounds.** Ask: "How far apart are the two closest fractions?" Let them run `close-values` with a fixed five rounds: it returns 2/997.

## Prerequisites

- Binary search on a sorted list.
- Two pointers that move in one direction.
- Comparing two fractions by cross-multiplying, so the numbers stay exact.
