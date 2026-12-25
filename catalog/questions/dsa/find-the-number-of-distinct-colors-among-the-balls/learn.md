## Pattern

Keep a count for each group, and move one item between groups at a time. The answer is the number of groups that still hold an item.

## Key insight

A query changes one ball, so it changes at most two counts: the color the ball leaves and the color it joins. Remove a color's entry when its last ball leaves. Then the number of entries is always the number of different colors on the balls.

## Questions that lead there

1. Show `question`. How would you answer after each query with no cleverness at all?
2. Show `recount`, then step through it. How many balls did each query change, and how many were read?
3. If 100,000 queries each paint a different ball, about how many reads is that?
4. When a ball is repainted, which colors can gain or lose a ball?
5. What must you know about the ball before you write down its new color?
6. A ball leaves a color. What tells you whether that color still counts?
7. Show `two-counts`, then step through it. Color 9 loses a ball twice. Why does its entry stay the first time and go the second time?
8. Show `same-and-back`, then step through it. What happens when a ball is painted with the color it already wears?
9. Show `empty-entry`, then step through it. Which entry should not be there, and what does it do to the answer?
10. Why does the number of entries never miss a color, and never count one too many?

## Traps

- **Remembering every color ever painted.** Ask: "Once ball 0 is painted over, is its old color still on any ball?" Let them run `color-leaves-trap`.
- **Keeping an entry with no balls.** Ask: "What does the count say for a color that every ball has left?" Let them run `empty-color-trap`.
- **Dropping a color when any ball leaves it.** Ask: "Could another ball still wear that color?" Let them run `example-1`.
- **Forgetting the old color.** Ask: "Which color did this ball wear before you painted it?" Let them run `one-ball-many`.

## Prerequisites

- Hash maps: looking up, adding and removing an entry by its key, and what each costs.
- Counting how often each value appears.
