## Pattern

Dynamic programming with a small state. Fix the target count, then go over the letters in order, carrying one cheapest total for each state the last letter can be in.

## Key insight

What a letter can pass on depends only on whether it was cleared or kept. So two totals are all the next letter needs: the cheapest with this letter cleared, and the cheapest with it kept at the target.

## Questions that lead there

1. Show `question`. Does the order of the letters matter, or only how many of each there are?
2. If I told you the final count for every letter that stays, what could happen to each letter?
3. What does it cost to clear a letter completely? What does it cost to keep it at the target?
4. An extra `b` must go, and `c` is one short. Can one operation fix both?
5. So what can a cleared letter pass on? What can a kept letter pass on?
6. How would you find the answer with no cleverness? Show `every-choice`, then step through it.
7. How many choices is that for 26 letters?
8. You have priced everything up to `b`. What do you need to remember before you price `c`?
9. Two plans both end with `b` kept. Can the dearer one ever win later?
10. Show `two-totals`, then step through it. At target 4, which total for `b` does the kept `c` build on, and why?

## Traps

- **Using only deletes and inserts.** Ask what changing one b to c does to both counts. Let them run `shift-trap`.
- **Letting a kept letter pass on all it had.** Only what is above the target is spare. Let them run `shift-trap`: this mistake returns 0.
- **Trying only counts already in the string.** The best target can be a count no letter has yet. Let them run `shift-trap`, where it is 3.
- **Forgetting that a cleared letter passes on too.** Ask where its occurrences could go. Let them run `stair-counts`.
- **Settling each letter alone.** The cheaper choice for one letter can cost more at the next. Let them run `letter-by-letter-trap`.
- **Keeping every letter.** Sometimes a letter should go. Let them run `stuck-at-z`.

## Prerequisites

- Counting letters into an array of 26.
- Building an answer step by step from smaller stored answers.
