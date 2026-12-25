## Pattern

An iterator over a sequence that is short enough to prepare in full. The constructor walks through the combinations in dictionary order, and each call reads one.

## Key insight

With at most 15 letters there are at most 6,435 combinations, so they can all be saved once. To get the following one, move the last pick that still has room one place right. Then put every pick after it straight behind it.

## Questions that lead there

1. Show `question`. In what order do the four combinations come, and why is mop after mnp?
2. If you remember only the last combination returned, how could you find the next one? Show `scan-again`, then step through it.
3. What does the second has_next in a row have to do? What did the call before it already know?
4. How many combinations can 15 letters give? Could you keep them all?
5. Show `walk` at its start. Why does the row of pick 0 end before the last letter?
6. After ace, which combination comes next? Which pick moved? Step once to check.
7. After aci, the last pick is at the end of its row. Which pick moves now, and where does the last pick go? Step on to check.
8. After agi, what happens to the two later picks? How do you know when to stop?
9. With the list ready, what is left for next and has_next to do? Show `read-calls`, then step through it.
10. Would counting through bit masks give the same list? Show `mask-order`.

## Traps

- **Stopping one short.** A loop that saves only after it finds a pick to move never saves the last combination. Ask: "Which combination has nothing after it, and who saves it?" Let them run `singles-in-order`.
- **Leaving the later picks where they are.** After ad, moving only the first pick gives bd and skips bc. Ask: "What is the smallest pair that starts with b?" Let them run `pairs-of-four`.
- **A has_next that moves on.** Ask: "If I ask has_next twice in a row, should the answer change?" Let them run `peek-twice`.
- **Counting through bit masks.** The masks find every combination, but in another order. Let them run `acegi-three`.

## Prerequisites

- Lists and positions in a string.
- Dictionary order for strings.
- Writing a small class with a constructor and two methods.
