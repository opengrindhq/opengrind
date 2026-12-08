## Pattern

Membership tests between two collections, where each value is asked about once.

## Key insight

Asking "is this value in the list?" by scanning the list costs a full pass each time. Put the values in a structure built for lookups, and each question becomes cheap. Repeats are dropped for free, because a set keeps one copy of each value.

## Questions that lead there

1. How many times would you scan the second list in the simplest version?
2. What could you build from a list once, so that each question is quick?
3. What happens to a value that appears three times in a list?
4. Does the first answer depend on the second list only through membership?
5. Why must the second answer be built from the second list?

## Traps

- **Keeping repeats.** Ask what the answer should show for a value that appears three times. Let them run `repeats`.
- **Comparing counts instead of membership.** Ask whether a value that is in both lists, but a different number of times, belongs in an answer. Let them run `uneven-counts`.
- **Forgetting the second direction.** Ask which list each value in the second answer has to be missing from. Let them run `subset`, where the second answer is empty but the first is not.

## Prerequisites

- Lists and simple loops.
- What a set is, and that checking membership in one is quick.
