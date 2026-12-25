## Pattern

Work from the total. Check that it can be made, then build one answer directly.

## Key insight

The average fixes what the lost rolls must add up to, and nothing else about them matters. Give every die the same share and hand out the remainder one pip at a time. Every die then shows a real face whenever an answer exists.

## Questions that lead there

1. Show `question`. What do we know about the lost rolls, and what don't we know?
2. How would you find a set that works with no cleverness at all? Show `every-face`, then step through it.
3. How many sets are there for 10 lost rolls? For 100,000?
4. The average and the number of rolls are both known. What does that say about all the rolls together?
5. Take away the recorded rolls. What is left for the lost ones? Show `fill-the-dice` and step as far as the purple pips.
6. What is the least that `n` dice can show? The most? Can they show everything between?
7. Now build one set. What is the simplest way to hand out the pips? Step to the end of `fill-the-dice`.
8. What happens to the pips that are left over? Why is there always room for them?
9. What if we forget them? Show `pip-forgotten`, then step through it.
10. What if we only check that the dice don't need too many pips? Show `below-one`, then step through it.

## Traps

- **Forgetting the remainder.** Ask: "Do your lost rolls add up to what they need?" Let them run `one-roll-remainder`.
- **Checking one end only.** Ask: "What is the least that one die can show?" Let them run `too-small-total`.
- **Expecting one exact list.** Any list that works is accepted. On `example-1`, `[1, 1, 5]` is as good as `[3, 2, 2]`.

## Prerequisites

- An average as a total divided by a count.
- Division with a remainder.
