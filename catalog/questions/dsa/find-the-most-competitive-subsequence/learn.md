## Pattern

A monotonic stack with a count: build the answer in one read, and let a smaller value push out bigger picks while enough values remain.

## Key insight

A bigger pick should go when a smaller value arrives, because lists are decided at the first place they differ. It may go only if the picks under it and the values still to read can fill all `k` places.

## Questions that lead there

1. Show `question`. Two lists have the same length. Which place decides between them?
2. The first pick should be as small as possible. Why can't it always be the smallest value in the list?
3. How many values must you hold back for the later places? Show `slots`, then step through it.
4. How many values does that read when `k` is 50,000? Which values does it read again and again?
5. Say your last pick is 6 and you read 3. Which list wins, the one that keeps 6 or the one with 3 in its place?
6. When would dropping the 6 be a mistake? What would you count to find out?
7. Show `one-pass`, then step through it. Stop when 1 arrives: may 8 go, and may 4 go?
8. What should happen when the new value equals the last pick, or when all `k` places are taken? Show `places-full`.
9. What goes wrong if you never count? Show `no-count`.
10. One value can drop many picks. Why is the whole read still linear?

## Traps

- **Dropping without counting.** Ask: "How many values can you still have if this pick goes?" Let them run `budget-trap`.
- **Leaving the new value out of the count.** Ask whether the value being read can still join. Let them run `unsorted-pair`.
- **Dropping only one pick.** Ask what the new value should be compared with next. Let them run `peak-then-drop`.
- **Dropping an equal pick, or taking the later of two equal values.** Ask which copy leaves more values to choose from. Let them run `tie-trap`.
- **Adding picks after all places are taken.** Let them run `rising`.

## Prerequisites

- Lists and a single pass over them.
- Adding and removing at the end of a list, which is a stack.
