## Pattern

A monotonic stack with two counts: build the answer in one read, and let a smaller letter push out bigger ones while the length and the quota can still be met.

## Key insight

A bigger letter should go when a smaller one arrives, because strings are decided at the first place they differ. It may go only if enough letters, and enough copies of the quota letter, can still be had without it.

## Questions that lead there

1. Show `question`. Two strings have the same length. Which place decides between them?
2. The first letter should be as small as possible. What are the two reasons it can't always be the smallest letter in the string?
3. How far may the first pick go? And when must a place hold the quota letter? Show `places`, then step through it.
4. How much does that read when `k` is 25,000 and all the letters are equal?
5. Say the last letter you kept is c and you read a. Which string wins, the one with c in that place or the one with a?
6. What must you count before you drop the c? What else must you count if it is a copy of the quota letter?
7. Show `one-read`, then step through it. Stop when a arrives: which letters may go, and which must stay?
8. Go on to the d. There is a free place, so why is d passed over?
9. What goes wrong if you count only the length? Show `no-quota`.
10. One letter can drop many. Why is the whole read still linear?

## Traps

- **Dropping a copy the quota needs.** Ask: "If this b goes, how many b's can you still have?" Let them run `keep-the-b`.
- **Dropping without counting the length.** Ask how many letters can still be had without the last one. Let them run `whole-string`.
- **Taking a place that is owed to the quota.** Ask: "How many places are left, and how many copies do you still owe?" Let them run `example-1`.
- **Never dropping a copy of the quota letter.** Ask whether another copy comes later. Let them run `b-in-the-middle`.
- **Dropping an equal letter.** Ask what the new one would improve. Let them run `pairs-and-run`.

## Prerequisites

- Strings and a single pass over them.
- Adding and removing at the end of a list, which is a stack.
- Counting from the right, to know how many copies come later.
