## Pattern

Go through the line from the right end, and keep on a stack only the people who can still be seen from further left.

## Key insight

A new person hides everyone shorter to their right from anyone further left. So those people are counted once, taken off and never looked at again. The people who stay get taller as you look right, and the new person also sees the first taller one.

## Questions that lead there

1. Show `question`. Why can the first person see the last one, but not the two crossed out?
2. For one pair, which single height between them do you need to know? What do you compare it with?
3. What is the simplest way to count for everyone? Show `scan-each-pair`, then step through it.
4. How many pairs is that for 100,000 people?
5. Person 1 is taller than persons 2 and 3. Will anyone to the left of person 1 ever see those two?
6. So if you came from the right end, whom could you forget when person 1 arrives?
7. Look at the people you keep. Who is the shortest, the nearest or the furthest? Why?
8. Whom does a new person look at first, and when can they stop? Show `people-in-view`, then step through it.
9. When a new person stops at somebody taller, is that person seen?
10. How many times can one person go on the stack, and come off? Show `skipped-pairs`, and ask why each cross is safe.

## Traps

- **Counting only the people taken off.** Ask how many people the person of height 6 sees. Let them run `blocked-by-taller`.
- **Going on the stack before counting.** Ask who is on top when the person looks. Let them run `single-person`.
- **Comparing only the viewer's height with the tallest between.** A shorter person behind somebody taller is hidden too. Let them run `falling-line`.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many people can come off the stack in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Walking an array from the right end.
- Keeping the largest value seen so far in a pass.
