## Pattern

Greedy matching of two lists by size, done once for the even numbers and once for the odd ones.

## Key insight

An even child and an odd child never want the same cookie, so the two groups are separate questions. Inside a group, with both lists sorted, each cookie needs comparing with one child only: the waiting child who needs least.

## Questions that lead there

1. Show `question`. Which cookies could the child who needs 4 take? Which would you give them?
2. In what order would you feed the children, and which cookie should each take? Show `smallest-fit`, then step through it.
3. How many pairs did that look at? How many is it for 100,000 children and 100,000 cookies?
4. Say both lists are sorted, and each cookie is offered only to the first child waiting. What could go wrong? Show `stuck-line`, then step through it.
5. Who held up the line, and did they ever compete with the child behind them for a cookie?
6. So how would you arrange the children and the cookies instead?
7. Inside the even group, a cookie is too small for the child who needs least. Can it feed any other waiting child there?
8. If it is big enough, why is it safe to give it to them? Show `two-walks`, then step through it.
9. In that picture, the 10 is left over and the child who needs 5 goes without. Why is that still the best?

## Traps

- **Ignoring parity.** Ask: "The cookie is big enough. Is that all the child asks for?" Let them run `one-child-wrong-parity`.
- **Keeping everyone in one line.** Ask: "This cookie is wrong for the first child. Could someone behind them use it?" Let them run `example-1`.
- **Demanding a strictly bigger cookie.** Ask: "Does a cookie the same size as the need do?" Let them run `single-match`.
- **Walking the groups unsorted.** Ask: "Who is first in the odd group, and who waits behind them?" Let them run `example-4`, where the child who needs 5 comes before the child who needs 3.
- **Reading past the last child in a group.** Ask what the code compares with once everyone in the group is fed. Let them run `spare-cookies`.

## Prerequisites

- Sorting a list of numbers.
- Telling even from odd with the remainder after dividing by 2.
- Walking two sorted lists in a single pass.
- Saying why a greedy choice is safe, at least informally.
