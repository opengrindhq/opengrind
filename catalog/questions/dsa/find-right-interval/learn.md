## Pattern

Sort the starts once, then use binary search on them for each interval. Each search looks for the first start that is far enough, not for an exact value.

## Key insight

If a start reaches an end, every larger start reaches it too. So in the sorted starts, the ones that reach an end are together on the right. The first of them is the partner's start.

## Questions that lead there

1. Show `question`. Which interval is the partner of interval 1? Why do the other two have none?
2. What would you do with no cleverness at all? Show `every-start`, then step through it.
3. In its last step, why is interval 3 its own partner?
4. How many looks is that for 20,000 intervals?
5. Suppose a start of 6 reaches an end. What do you know about a start of 9, without comparing it?
6. How could we arrange the starts so that this helps? Show `tail`, then step through it.
7. Where in the ordered row is the partner's start? How do we know which interval it came from?
8. We only need the place where the blue side begins. Which start would you test first, and what does each result rule out? Show `search`, then step through it.
9. When the start you test reaches the end, why keep its place?
10. Why is there a place past the last start?

## Traps

- **Taking the first start that is far enough.** Ask whether the first one in the list is always the smallest. Let them run `first-fit-trap`.
- **Leaving out a start equal to the end.** Ask whether an interval can be its own partner. Let them run `self-match`.
- **Returning the place in the sorted list.** Ask which list the answer's index belongs to. Let them run `shuffled-order`.
- **Starting hi at the last index.** Ask what the search returns when no start is far enough. Let them run `single-high`.

## Prerequisites

- Sorting a list of indices by a value each one points to.
- Binary search on a sorted list.
