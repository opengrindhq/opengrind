## Pattern

A stateful object with a current position in a history, where one operation cuts the history and others only move the position.

## Key insight

A visit throws away everything ahead of the current page and adds one page at the end. Back and forward only move a marker, and the marker must stop at both ends of the history.

## Questions that lead there

1. After you visit a new page, which pages can you still reach by going forward?
2. If you go back two pages and then visit, what should forward show afterwards?
3. What is the most a back can do when you are already on the first page?
4. If the history is one list, what does the current page correspond to in it?
5. How much of the list does a visit have to touch?

## Traps

- **Keeping the forward pages.** Ask: "After you go back and then visit, can forward still reach the old pages?" Let them run `visit-drops-forward`.
- **Going past the first page.** Ask what position a back of 3 gives you from the second page. Let them run `back-past-start`.
- **Stepping forward with nothing ahead.** Ask what forward returns when there is no page ahead. Let them run `forward-empty-then-visit`.

## Prerequisites

- Lists and indexes, including negative indexes.
- Clamping a value between a lower and an upper limit.
- Writing a class with state that changes between calls.
