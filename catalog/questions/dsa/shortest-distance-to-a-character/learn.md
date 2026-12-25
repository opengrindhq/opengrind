## Pattern

Two passes in opposite directions, each remembering the last match it met, then the smaller of the two distances.

## Key insight

On one side of an index, the nearest copy is always the last one the walk passed. A walk from the left settles the left side, a walk from the right settles the right side, and the smaller distance wins.

## Questions that lead there

1. Show `question`. What is the distance at position 0? At position 3? Which copies did you look at?
2. How would you fill in every distance with no cleverness at all? Show `every-copy`, then step through it.
3. If half of 10,000 letters are the wanted one, how many measurements is that?
4. Look only at copies on the left. If you have passed several, which one is nearest?
5. So what must a walk from the left remember, and what happens to it when a new copy comes? Show `left-walk`, then step through it.
6. What should a position hold before any copy has come? Why is the length of the string a safe choice?
7. At the end of that walk, which two distances are wrong, and why?
8. What walk would fix those? Show `right-walk`, then step through it.
9. In the walk back, when may a distance change, and when must it stay?
10. Could a copy that neither walk measured from this position be closer?

## Traps

- **Measuring only to the left.** Ask: "Is there a copy just ahead of position 2?" Let them run `b-between`.
- **Measuring only to the first copy.** Ask what a second copy changes. Let them run `repeat-b-trap`.
- **Starting the remembered position at 0.** That invents a copy at the start of the string. Let them run `lone-f-at-end`.
- **Keeping the remembered copy for the walk back.** The copy is then behind the walk, and the distances go negative. Let them run `lone-f-at-start`.
- **Overwriting in the walk back.** Ask: "Can a distance grow in the second walk?" Let them run `example-1`.

## Prerequisites

- Strings, and reading them by index.
- Loops that run forwards and backwards.
- The distance between two positions as a difference.
