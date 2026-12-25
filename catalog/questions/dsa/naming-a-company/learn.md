## Pattern

Group the items by a shared part, then count valid pairs between two groups with one multiplication.

## Key insight

A word keeps its tail in a swap, so it fails with every word of the other group at once when that group already has its tail. Drop those words from both groups. Every word left on one side works with every word left on the other, so the two counts multiply.

## Questions that lead there

1. Show `question`. What changes in each word, and what stays the same?
2. How would you count the names with no cleverness at all? Show `every-pair`, then step through it.
3. How many ordered pairs is that for 50,000 ideas?
4. Take "bat" and any idea that starts with "c". What does "bat" become? Does it matter which "c" word you picked?
5. So if "cat" is in the list, how many of the "c" words can "bat" pair with?
6. How could you arrange the ideas so that a whole group is settled together?
7. Show `blocks` up to the first shared tail. Which cells are crossed out, and why is it a whole row and a whole column?
8. How many pairs are left in the block? Step through the rest of `blocks`.
9. What happens to two ideas with the same first letter?

## Traps

- **Never looking the new words up.** Ask what "bob" and "rob" become. Let them run `shared-tail`.
- **Checking only one new word.** Ask what the second word becomes. Let them run `one-side-trap`, where one new word is free and the other is taken.
- **Counting each two ideas once.** Ask whether the other order gives the same name. Let them run `two-way-pair`.
- **Using a 32-bit total.** Ask how large the answer can get. Let them run `large-spread-tails`, which passes the signed 32-bit limit.

## Prerequisites

- Hash sets and lookups.
- Counting pairs between two groups by multiplying their sizes.
