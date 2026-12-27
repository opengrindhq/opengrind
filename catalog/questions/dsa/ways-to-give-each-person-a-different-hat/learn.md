## Pattern

Bitmask dynamic programming: take the hats one at a time, and keep one count for each group of people who have a hat.

## Key insight

Once a hat has been offered, it never matters again who took it. Only the group of people already served affects what comes next, and ten people make just 1,024 groups.

## Questions that lead there

1. Show `question`. Why can't you multiply the lengths of the lists?
2. How would you count the ways with no cleverness at all? Show `every-assignment`, then step through it.
3. How many ways are there for ten people who like all 40 hats?
4. Look at the two orange boxes. What is the same about them?
5. If you remembered work by which hats are taken, how many sets of hats could there be?
6. Which are there fewer of, people or hats? So which would you rather remember?
7. Suppose the hats go one at a time, and each picks a person or nobody. What do you need to know from the earlier hats? Show `same-group`.
8. A hat comes up. From one group, which groups can it lead to, and what happens to their counts? Show `sweep`, then step through it.
9. What happens to the counts when a hat isn't used?
10. How can one integer say which people have a hat?
11. In what order should you go through the groups, so that one hat serves only one person? Show `smallest-first`, then step through it.

## Traps

- **Going through the masks from small to large.** Ask: "You changed that count a moment ago. Which hat is already in it?" Let them run `shared-pair`.
- **Starting every count at zero.** Ask: "How many ways are there to serve nobody?" Let them run `example-1`.
- **Losing the ways that skip a hat.** This happens when each hat gets a fresh list of counts and the old counts aren't copied in. Ask: "Must every hat be worn?" Let them run `example-3`.
- **Leaving out the modulus.** Ask how large the count gets for ten people who like every hat. Let them run `all-hats-ten`.

## Prerequisites

- Trying every choice with recursion, and undoing a choice.
- Setting and testing one bit of an integer.
- Filling a table of counts from earlier counts.
