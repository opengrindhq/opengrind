## Pattern

Count each letter, then pick the best count on each side of a subtraction by itself.

## Key insight

The odd count and the even count are chosen separately. A larger odd count always helps, and so does a smaller even count. So the best pair is the largest odd count with the smallest even count.

## Questions that lead there

1. Show `question`. Which letters here have an odd count, and which have an even one? How would you find out with one reading?
2. Show `count-letters`, then step through it. Why does a row keep changing colour? When can we trust its colour?
3. Once you have the counts, do you still need the string?
4. With no cleverness at all, how would you find the best pair? Show `every-pair`, then step through it.
5. Can a difference be negative? What does that mean for the value you start the best from?
6. Look along one row of the grid. Which even count gives the larger difference, and why?
7. Look down one column. Which odd count gives the larger difference?
8. So do you need to try the pairs? What would you keep while you look at the counts once?
9. Show `pick-sides`, then step through it. At each cross, ask which pairs are gone and why none of them could win.
10. In code, you may have 26 counters. What does a counter at 0 mean here?

## Traps

- **Most common minus least common.** Ask which of the two counts has to be odd. Let them run `ignored-parity`: this returns 3, and the answer is -1.
- **Letting a count of 0 take part.** 0 is even, but that letter isn't in the string. Let them run `two-step`: this returns 3, and the answer is 1.
- **Taking the largest even count.** Ask whether we want to take away more or less. Let them run `four-odd-even`: this returns 1, and the answer is 3.
- **Starting the best difference at 0.** Every difference can be negative. Let them run `shortest-odd-even`: this returns 0, and the answer is -1.

## Prerequisites

- Counting items in one pass, with an array of 26 counters or a dictionary.
- Telling odd from even with the remainder after dividing by 2.
