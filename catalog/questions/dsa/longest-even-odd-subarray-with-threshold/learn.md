## Pattern

A single pass that carries one count: it grows while the rules hold, and goes to one or to zero when they break.

## Key insight

The longest stretch ending at a number depends only on that number, the one before it, and the length of the stretch ending there. So one count is enough, and no number needs a second look.

## Questions that lead there

1. Show `question`. Which numbers can a stretch begin on? Which numbers can no stretch hold?
2. How would you find the longest stretch with no cleverness at all? Show `every-start`, then step through it.
3. Look at the walk from the 6. Which numbers did it read that an earlier walk had already read?
4. Can a walk that starts inside a stretch ever be the longest? Why not?
5. Say the stretch ending at the previous number has length 3. When does this number make it 4?
6. Say this number can't join. When is the count one, and when is it zero?
7. So what do you need to remember, and what can you forget? Show `one-pass`, then step through it.
8. What happens when two even numbers meet? Show `restart`, then step through it.
9. What if the count always went to zero there? Show `never-restarts`, then step through it.
10. What if we checked the cap only on the first number? Show `cap-once`, then step through it.

## Traps

- **Going to zero when two even numbers meet.** Ask: "Which stretch does the second even number belong to?" Let them run `even-restart`.
- **Checking the cap only on the first number.** Ask: "What if a number in the middle is over the cap?" Let them run `over-cap-inside`.
- **Beginning on an even number over the cap.** Ask: "The first number is even. Is that enough?" Let them run `cap-at-start`.
- **Leaving out a number equal to the cap.** Ask what "at most" says about it. Let them run `threshold-equal`.
- **Beginning on an odd number.** Ask for the answer when every number is odd. Let them run `all-equal-odd`.

## Prerequisites

- Looping over a list with an index.
- Keeping the largest value seen so far.
- Telling even from odd with the remainder after dividing by 2.
