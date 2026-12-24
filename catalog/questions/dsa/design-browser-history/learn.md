## Pattern

A list with a current position. Most calls only move the position, and one call cuts the list after it.

## Key insight

Going back and forward never changes the order of the pages, only which one you are on. So the pages can stay in one list while a marker moves. Only a visit changes the list: it cuts the pages after the marker and adds one.

## Questions that lead there

1. Show `question`. After `back(2)`, which page is the tab on? Which pages could `forward` still reach?
2. Then the test visits mail.io. Which pages can `forward` reach now?
3. If the pages are kept in a list, what else must the tab remember?
4. A simple visit builds a new list of the pages it keeps. Show `copying`, then step through it. How many pages does each visit copy?
5. Which pages does a visit really change? Could the others be left alone?
6. Suppose the pages behind and the pages ahead sit in two stacks. What should be on top of each? Show `two-stacks`, then step through it.
7. In `two-stacks`, how many pages does `back(2)` move? Did their order change?
8. So what is the least that `back` has to change? Show `marker`, and step to `back(2)`.
9. What must a visit do to the pages after the marker? Step through the rest of `marker`.
10. What if a visit cuts nothing? Show `insert-trap`.
11. One visit can cut many pages. How many times can one page be cut? What does that say about a long run of calls?

## Traps

- **Keeping the pages ahead after a visit.** Ask: "After you go back and then visit, can forward still reach the old pages?" Let them run `visit-drops-forward`, then step through the picture of leaving the pages ahead in place.
- **Going past the first page.** Ask: "From place 2, what does back(3) do to the position?" Let them run `back-past-start`.
- **Going past the last page.** Ask: "What does forward return when no page is ahead?" Let them run `visit-then-forward`.
- **Cutting one page too many.** Ask: "Should the page you are on survive a visit?" Let them run `back-then-visit-twice`.

## Prerequisites

- Lists: reading by index, adding at the end, cutting off the end.
- Stacks: push, pop, and what the top means.
- Keeping a number between a lowest and a highest value.
- Writing a class whose calls share state.
