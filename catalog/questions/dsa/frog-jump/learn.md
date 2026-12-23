## Pattern

Dynamic programming on a state of two parts: the stone the frog is on, and the length of its last jump.

## Key insight

How the frog got to a stone doesn't matter, only its last jump does. So keep, for each stone, the set of jump lengths that can land on it. Go through the stones in order, and each stone and length is worked out once.

## Questions that lead there

1. Show `question`. The first jump is 1. Which lengths can the next jump have?
2. Is it safe to always take the longest jump? Show `longest`, then step through it.
3. The frog stands on stone 7 after a jump of 3. What do you need to know to list its next jumps?
4. Why does counting the last jump as 0 at the start give the right first jump?
5. How would you find the answer with no cleverness at all? Show `every-jump`, then step through it up to the first stuck route.
6. The search comes back to stone 3 with a different last jump. Is that repeated work?
7. Then it comes back to stone 5 with the same last jump. What is different now? Step to the orange circles.
8. So what could each stone keep, to make that second visit free? Show `sets`, then step through it.
9. In what order must the stones be handled, so that a set is complete before you read it?
10. Where is the answer when every stone is done?

## Traps

- **Always taking the longest jump.** Ask what a shorter jump from the same stone would keep possible. Let them run `greedy-longest-trap`.
- **Never shortening a jump.** Ask which lengths may follow a jump of 3. Let them run `never-shorter-trap`.
- **A first jump longer than 1.** Ask what the last jump counts as before the frog has moved. Let them run `two-stones-far`.
- **Keeping only one length for each stone.** Stone 3 in `example-4` has two. Ask whether both allow the same next jumps, then let them run `greedy-longest-trap`.
- **Allowing a jump of 0.** Ask where the frog lands, and which set that would change.

## Prerequisites

- Sets, and a hash map that finds a stone by its position.
- Trying every choice and going back when stuck.
- Seeing that two routes to the same state need working out only once.
