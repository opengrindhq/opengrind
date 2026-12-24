## Pattern

Greedy: cut `target` into pieces from the front, and let each walk through `source` take as many letters as it can.

## Key insight

What is left of `target` never needs more pieces when it is shorter, because a plan for the longer rest still works with its first letters dropped. So taking the most on every walk is always safe.

## Questions that lead there

1. Show `question`. Can one subsequence of `source` spell all of `target`? How would one walk through `source` tell you?
2. Where could the first piece stop? Is there more than one choice?
3. With no cleverness, how would you find the best place to stop? Show `every-cut`, then step through it.
4. Read the finished counts from left to right. What do you notice?
5. You have a plan for the letters from one box on. How do you get a plan for the letters from the next box on?
6. So could stopping a piece early ever help?
7. What does that let you skip? Show `walks`, then step through it.
8. When the next walk starts, where are you in `source`, and where are you in `target`?
9. What happens if `target` has a letter that `source` lacks?

## Traps

- **Trying one walk only.** Ask: "Can you read cba from abc in one walk from left to right?" Let them run `reversed-trap`.
- **Dropping the last walk.** Ask whether a walk that uses up the target early still made a piece. Let them run `partial-last-pass`.
- **Skipping the check for a missing letter.** Ask what a walk does when no letter of the source fits. Let them run `letter-missing`: the loop never ends.

## Prerequisites

- Subsequences: deleting letters but keeping the order of the rest.
- Walking two strings at once, with a position in each.
