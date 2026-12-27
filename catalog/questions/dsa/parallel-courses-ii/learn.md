## Pattern

Bitmask dynamic programming: one best count for each set of finished courses.

## Key insight

Only the set of finished courses matters, not the order they were taken in. So keep the fewest semesters for each set, and fill each semester as far as it goes.

## Questions that lead there

1. Show `question`. Which courses could you take in the first semester?
2. When more courses are open than fit, how would you choose? Try taking the ones that unlock the most.
3. Show `most-unlocks`, then step through it. Which course should not have waited?
4. Can you see that from the count of arrows alone? What if we can't trust any quick rule?
5. Show `fill-the-gap` with its empty place. Is there ever a reason to leave that place empty?
6. Now show the rest. What could go wrong when a course moves forward? Does anything?
7. Two plans have finished the same courses in a different order. What differs in what they still have to do?
8. So what do you need to remember about each set of finished courses?
9. Show `finished-sets`, then step through it. What happens when a set is reached a second time?
10. In what order can you visit the sets, so that each count is final before you use it?

## Traps

- **Taking the courses that unlock the most.** Ask whether every unlock is worth the same. Let them run `unlock-count-trap`, where this returns 4 and the answer is 3.
- **Taking the lowest numbers first.** Ask which open course has another waiting on it. Let them run `example-2`, where this returns 3 and the answer is 2.
- **Letting a course join its prerequisite in the same semester.** Ask when the first course is finished. Let them run `chain-of-seven`, where this returns 4 and the answer is 7.
- **Always choosing exactly as many as the limit.** Ask what happens when only one course is left. Let them run `example-3`, where the last course never gets a semester.
- **Using a formula.** The longest chain and the courses divided by the limit are both lower bounds, and the larger can still be too low. Let them run `star-of-eight`, where it gives 3 and the answer is 4.

## Prerequisites

- Reading pairs as arrows, and telling which courses are open.
- Bits of a number: setting one with OR, and testing with AND.
- Filling a table from smaller cases to larger ones.
