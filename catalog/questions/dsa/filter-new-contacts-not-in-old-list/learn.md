## Pattern

Read one list once into a set for each field, then answer "is it there?" for each item of the other list.

## Key insight

A new contact doesn't need to know which old contact it matches, only whether one exists. A set of the old names and a set of the old phones answer that in two lookups, however long the old list is.

## Questions that lead there

1. Show `question`. Which new contacts would you drop, and what gave each one away?
2. How would you check one new contact with no cleverness at all? Show `every-pair`, then step through it.
3. Which rows of the grid take the most comparisons, the dropped contacts or the kept ones? Why?
4. How many comparisons could that be for 100,000 contacts in each list?
5. Every row reads the same old list again. What do we want to know about a name, in one yes-or-no question?
6. What could you build from the old list, once, to answer that question quickly?
7. Should the names and the phones go in together? What if someone's name is `555`?
8. Show `two-lookups`, then step through it. What does a red row tell you, and what does it not tell you?
9. When both lookups say no, why is the whole row ruled out?

## Traps

- **Checking only the name.** Ask: "Is the same phone enough on its own to drop a contact?" Let them run `phone-only-trap`.
- **One set for both fields.** Ask: "Can a name match a phone number?" Let them run `cross-field-trap`.
- **Dropping only when both fields match.** Ask: "Does the rule say and, or does it say or?" Let them run `single-drop`.
- **Turning phones into numbers.** Ask: "Are `0123` and `123` the same text?" Let them run `leading-zero-phone`.
- **Dropping repeats inside the new list.** Ask: "Does the rule ever compare two new contacts?" Let them run `repeated-old`.

## Prerequisites

- Lists, and reading two parallel lists by the same position.
- What a set is, and that checking whether a value is in it takes constant time on average.
