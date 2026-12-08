## Pattern

Scan from one end, keep the letters you have not removed yet, and check the top of that kept run after each push.

## Key insight

Read from the end, so every letter still to come sits to the left. The kept letters never contain a match, so a new match must include the letter just read. Checking the top after each push catches every match, including the ones a removal creates.

## Questions that lead there

1. When two copies overlap, which copy does the task remove first?
2. Read the list from the back. What happens to the letters on either side of a removed copy?
3. After a removal, which two letters become neighbours, and could they spell the pattern?
4. Where can a new copy start, compared with the letters you have already kept?
5. How much work does checking the top letters cost after each push?

## Traps

- **Reading from the front.** Ask which copy the task removes first when two overlap. Let them run `trap-left-to-right`.
- **Skipping the recheck.** Ask which letters become neighbours after a removal. Let them run `trap-no-recheck`.
- **Stopping after one pass.** One removal can create another copy, and that one can create another. Let them run `deep-cascade`.
- **Forgetting the empty result.** When every letter goes, the answer is an empty list. Let them run `whole-is-pattern`.

## Prerequisites

- Walking a linked list and building a new one.
- Using a stack to keep the letters you have not removed yet.
- Comparing a short run of letters with a pattern.
