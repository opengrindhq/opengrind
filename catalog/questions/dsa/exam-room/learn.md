## Pattern

A design problem where each call must be fast. Keep one entry for each gap in a heap, touch only the gap a call changes, and skip old entries when they reach the front.

## Key insight

A gap's best seat depends only on its two ends. So a call changes only the gap it splits or the gaps it joins. Every other gap keeps the same best seat, and never needs measuring again.

## Questions that lead there

1. Show `question`. Where does the third student sit, and why not seat 4?
2. The row can have a billion seats. In a gap between two students, which seats are worth looking at?
3. What if one end of the stretch is the end of the row, with nobody there? Where is its best seat?
4. How would you place each student with no cleverness at all? Show `scan`, then step through it.
5. Compare steps 4 and 6 of that picture. What did we measure twice, and did it change in between?
6. When a student sits down, which gaps change? When one leaves?
7. If you store each gap's best seat, which one do you want on each arrival? What hands it to you quickly?
8. Show `one-gap-a-call`, then step to the fourth student. What happened to the front entry, and which entries are new?
9. When the student in seat 4 leaves, two entries are out of date. Where are they, and what would it cost to dig them out?
10. Step to the end. What stopped the last student from taking seat 6?
11. How do you find the two neighbours of a student who leaves?
12. What does a call cost now? Which call can be slow, and why is it fine on average?

## Traps

- **Forgetting the far end.** Ask: "Can the second student sit in the last seat?" Let them run `far-end`.
- **Letting the later seat win a tie.** Ask: "Two seats are equally far. Which one does the rule pick?" Let them run `tie-lowest`.
- **Sitting in a stale gap.** Ask: "Is that entry's gap still open?" Let them run `example-4`, then step through the picture from question 8.
- **Ordering gaps by width.** A gap can be one seat wider and its middle no farther away. Ask how far the middle of 2 to 5 is, and of 0 to 2. Let them run `example-4`.
- **Using the middle of a stretch at the end of the row.** Ask: "Who sits at seat 0 now?" Let them run `leave-then-refill`.
- **Forgetting the joined gap when a student leaves.** Let them run `example-3`.
- **Reading the heap when the row is empty again.** Ask: "Which entries are left once the last student leaves?" Let them run `empty-again`.

## Prerequisites

- A heap: it keeps its smallest entry in front, and adds or removes one in O(log n).
- Binary search on a sorted array, or your language's sorted set: `set` in C++, `TreeSet` in Java.
- Designing a class whose methods keep several fields in step.
