## Pattern

One pass over the list, keeping the best answer seen so far.

## Key insight

Every position holding the target is a candidate, on either side of start. Only the smallest distance is returned, so one number is all you need to keep.

## Questions that lead there

1. Show `question`. Which positions could be the answer, and which can't?
2. How far is position 0 from start? How do you work that out for a match on the left and for one on the right?
3. Position 3 is start itself. Why isn't the answer 0 here?
4. How would you find the smallest distance in the plainest way? Show `list-distances`, then step through it.
5. How long can that list of distances get?
6. Position 0 is 3 away and position 2 is 1 away. After you see position 2, can position 0 ever be the answer?
7. So how much do you need to remember? Show `scan-once`, then step through it.
8. What should `best` hold before the first match?
9. At the last match, why does `best` stay the same?

## Traps

- **Stopping at the first match from the left.** Ask: "Could a later one be closer?" Let them run `later-match-closer`.
- **Looking to the right of start first.** Ask what sits one step to the left. Let them run `match-left-closer`.
- **Forgetting the absolute value.** Ask what i minus start gives for a match on the left. Let them run `left-only`.
- **Returning the position, not the distance.** Ask what the question wants back. Let them run `both-ends`.
- **Starting best at 0.** No distance is smaller than 0, so best never changes. Let them run `far-end`.

## Prerequisites

- Arrays and a single pass over them.
- The absolute value of a difference.
