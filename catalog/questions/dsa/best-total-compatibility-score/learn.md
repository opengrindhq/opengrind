## Pattern

Bitmask dynamic programming: one best total for each set of mentors taken.

## Key insight

Pairings that took the same mentors leave the same mentors free, for the same next student. So only the best total for each set of mentors matters.

## Questions that lead there

1. Show `question`. How many points does S0 score with M0, and with M2?
2. Would it work to let each student in turn take the best free mentor? Show `best-free`, then step through it. What did S0's choice cost S1?
3. How could you be sure of the highest total, with no cleverness at all? Show `every-pairing`, then step through it.
4. How many pairings are there for eight students? And for twelve?
5. In the tree, find two circles that used the same two mentors. What is different for S2 after one and after the other?
6. So which of those two totals is worth keeping?
7. What would you store, then, and for which sets? Show `every-set`, then step through it.
8. How do you know which student is next, from the mentors taken alone?
9. How can one integer say which mentors are taken?
10. In what order can you go through those integers, so that a total is final before you go on from it?
11. Which integer holds the answer?

## Traps

- **Taking the best free mentor each time.** Ask: "What does this choice leave for the next student?" Let them run `example-4`. It gives 2, and the answer is 4.
- **Letting two students share a mentor.** Ask: "Both students score highest with the same mentor. Who gets it?" Let them run `example-4`. Sharing gives 5, which no real pairing reaches.
- **Keeping the last total instead of the best.** Ask: "A lower total reaches a box later. What should the box hold?" Let them run `example-3`, where the last total to arrive is 3.
- **Reading the wrong box at the end.** Ask: "What does `1 << m - 1` work out first?" Let them run `example-3`.
- **Not freeing a mentor after trying it.** In the search, only the first pairing is ever finished. Let them run `example-1`.

## Prerequisites

- Counting the places where two lists of the same length agree.
- Setting, testing and counting the bits of an integer.
- Filling a table from smaller cases to larger ones.
