## Pattern

Sort values into groups by what matters about them, then compare group sizes instead of values.

## Key insight

Whether two values can pair depends only on what each leaves after dividing by k. The two leftovers must add up to 0 or to k. So partner groups must be the same size, and a group that is its own partner must have an even size.

## Questions that lead there

1. Show `question`. Must a value pair with its neighbour?
2. How would you find a partner for the first value? What about the next one? Show `find-partner`, then step through it.
3. In that list, 7 could take -1 or 5. Does it matter which? What do -1 and 5 have in common?
4. So what is the only thing we need to know about a value? Show `count-groups`, then step through it.
5. Which group does -1 join when k is 6?
6. When k is 6, which group can group 1 pair with? What must be true of their sizes?
7. Which groups can pair only with themselves? What does that ask of their size?
8. Show `match-groups`, then step through it.
9. What does a list that can't be split look like? Show `no-partner`, then `left-alone`.

## Traps

- **Forgetting the group that is its own partner.** Ask: "Every group matches its partner's size. Is that enough?" Let them run `half-remainder-odd`.
- **Pairing neighbours.** Ask: "Must the first value pair with the second?" Let them run `pairs-across-list`.
- **Negative values.** In most languages, dividing -7 by 5 leaves -2, and dropping the minus sign gives the wrong group. Ask: "How far is -7 above the multiple of 5 just below it?" Let them run `mixed-signs`.

## Prerequisites

- Counting values with an array.
- What is left over when one integer is divided by another, for negative integers too.
