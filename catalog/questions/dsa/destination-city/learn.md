## Pattern

Collect one side of every pair in a set, then find the item on the other side that is missing from it.

## Key insight

Every city except the destination has a path leaving it, so it starts some path. The destination is the one ending city that is missing from the starts.

## Questions that lead there

1. Show `question`. The paths are listed in any order. Where does this trip end, and how did you tell?
2. What is true of the last city, and of no other city on the trip?
3. Take one ending city. How would you check that no path leaves it, with no cleverness at all?
4. Show `search-each`, then step through it. When can a row stop early, and when must it read every start?
5. Each row reads the same starts again. What could you remember, so that you read them only once?
6. Show `collect`, then step through the first pass. What does it mean when a city on the trip turns blue?
7. Why do we wait until every start is in the set before looking up an end?
8. Step through the second pass. What does it prove when an end is in the set, and when it is missing?
9. Why is it safe to stop at the first missing end?

## Traps

- **Trusting the last path.** Ask: "Does the order of the list tell you the order of the trip?" Let them run `reverse-input-order`.
- **Checking while still collecting.** Ask: "The end isn't in the set yet. Could its path come later in the list?" Let them run `sorted-order`.
- **Folding case.** Ask: "Are two names that differ only in capital letters the same city here?" Let them run `case-sensitive`.
- **Trimming spaces.** Ask: "Is a name with a space at its end the same as the name without it?" Let them run `trailing-spaces`.

## Prerequisites

- Reading pairs out of a list of lists.
- What a set is, and what one lookup in it costs.
