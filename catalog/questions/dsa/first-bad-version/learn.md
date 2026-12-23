## Pattern

Binary search for where a yes-or-no answer changes. The versions go from good to bad once, so keep the range that holds the change and check its middle.

## Key insight

A good version rules out itself and everything before it. A bad version rules out only what comes after it, because it may be the first bad one itself.

## Questions that lead there

1. Show `question`. Once a version is bad, what do you know about every version after it?
2. How would you find the first bad version with no cleverness at all? Show `one-by-one`, then step through it.
3. How many versions does each good check rule out? How many checks could 2 billion versions take?
4. Show `one-check` up to the good check. Version 3 is good. What does that say about versions 1 and 2?
5. Now version 8 is bad. Which versions can you cross out? Can you cross out version 8 itself? Then show the bad check.
6. Which version should you check so that either answer rules out about half? Show `halve`, then step through it.
7. When `lo` and `hi` meet, do you need to check the version that is left? Show `never-checked`, then step through it.
8. How many checks does that take for about 2 billion versions?

## Traps

- **Dropping a bad middle.** Ask: "Could the version you just checked be the first bad one?" Let them run `odd-length-middle`, then show dropped-middle and step through it.
- **Stopping at the first bad version you happen to check.** Ask: "Could an earlier version also be bad?" Let them run `any-bad-trap`.
- **Leaving out the last version.** Ask what the answer is when only the final version is bad. Let them run `last-version-bad`.
- **Adding the two ends directly.** In C++ and Java the sum can overflow. Ask what `lo + hi` is when n is the largest allowed. Let them run `top-limit-bad`.

## Prerequisites

- Searching a sorted list by checking its middle.
- Keeping a low and a high end that always hold the answer between them.
