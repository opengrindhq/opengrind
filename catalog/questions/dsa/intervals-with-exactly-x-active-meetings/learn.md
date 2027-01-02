## Pattern

A sweep line: write +1 at each start and −1 at each end, then walk the moments in time order with a running count.

## Key insight

The count can only change where a meeting starts or ends. So one count holds for a whole gap between two neighbouring moments, and the next count is the last one plus the change written there.

## Questions that lead there

1. Show `question`. How many meetings are active at 3? At 5? And at 4, where one ends?
2. Time can run to a billion. Do we have to count at every moment? Where can the count change?
3. So what is true of the count inside a gap between two neighbouring moments?
4. How would you get the count of one gap with no cleverness? Show `ask-all`, then step through it.
5. Stop where the gap from 4 to 5 is counted. It is exactly 2 again. Is that a new window or the same one?
6. How many questions is that for 100,000 meetings? How many answers change from one column to the next?
7. If you know the count of one gap, what do you need to know to get the next? Show `changes`, then step through it.
8. What should the box at 4 hold, where one meeting ends and another starts?
9. Now get every count from those boxes. Show `walk`, then step through it.
10. Why must the moments be in time order before the walk?
11. What if we forget to look at the last window before adding a gap? Show `split`, then step through it.

## Traps

- **Not joining gaps that touch.** A change of 0 still cuts a gap in two. Let them run `touching-trap`.
- **Counting a meeting at its own end.** Asking `start <= t <= end` counts it one gap too long. Let them run `example-1`.
- **Walking the moments in the order they were written.** The meetings come in any order. Let them run `unsorted`.
- **Ordering numbers as text in JavaScript.** A plain `sort()` puts 100 before 20. Let them run `nested`.

## Prerequisites

- Putting a list in order.
- A dictionary that adds up a number for each key.
