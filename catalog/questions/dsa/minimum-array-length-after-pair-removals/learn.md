## Pattern

Greedy by counting: the number with the most copies decides how many can be left, so count its copies and use a formula.

## Key insight

A pair holds two different numbers, so it takes away at most one copy of the most common number. Every copy needs one of the others to leave with. When the copies outnumber the others, the extra copies are left. Otherwise everything can leave, except one number when the length is odd.

## Questions that lead there

1. Show `question`. Which two numbers could leave together? How many are left after that?
2. What would you try first on a longer list? Show `from-front`, then step through it. Which numbers get stuck?
3. Could a different choice of pairs have done better? What did the blue pair waste?
4. Take one number with many copies. How many of its copies can one pair hold?
5. So what does each copy need before it can leave? Show `limit` one stage at a time.
6. With `most` copies among `n` numbers, how many are left when the copies outnumber the others?
7. Now say no number fills more than half the list. Show `halves` one stage at a time. Why can partners never be equal?
8. What changes in that pairing when the length is odd?
9. The answer needs only one count. Where do the copies sit in a sorted list? Show `scan`, then step through it.
10. What does the formula give for a list of one number?

## Traps

- **Returning the length modulo 2.** Ask what happens to five 2s when there are only two others. Let them run `majority-at-end`.
- **Pairing from the front.** Ask which numbers are still there once the small ones are gone. Let them run `front-pairing-trap`.
- **Updating the longest run only when a run ends.** Ask what happens when a run reaches the end of the list. Let them run `two-equal`.

## Prerequisites

- Reading a sorted list for runs of equal numbers.
- Keeping a running count and a best count at once.
- The remainder after dividing by 2, for odd and even lengths.
