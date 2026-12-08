## Pattern

Keep a count for each group, and move items between groups as they change. The answer is the number of groups that are not empty.

## Key insight

A repaint changes only two counts: the color the ball leaves and the color it joins. So the number of colors can be kept up to date with one step per query, instead of counted again from scratch.

## Questions that lead there

1. If you recount the colors after every query, how much work is that over all the queries?
2. When ball 0 is repainted, which colors change, and which stay the same?
3. Can a color ever come back after no ball wears it?
4. What do you need to know about a ball before you repaint it?
5. How do you know when a color has stopped counting?

## Traps

- **Remembering every color ever used.** Ask whether a color still counts once no ball wears it. Let them run `color-leaves-trap`.
- **Keeping a color with zero balls.** Ask what the count should be for a color that every ball has left. Let them run `empty-color-trap`.
- **Dropping a color when one ball leaves it.** Ask whether a color survives while another ball still wears it. Let them run `shared-after-repaint`.

## Prerequisites

- Hash maps: looking up, adding and removing keys.
- Counting with a map.
- Reasoning about the total work over a sequence of updates.
