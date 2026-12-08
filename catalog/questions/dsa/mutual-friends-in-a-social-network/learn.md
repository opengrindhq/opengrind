## Pattern

Lookup set: load one list into a set once, then test each item of the other list against it.

## Key insight

Checking whether one person is on a long list is slow. Load one list into a set, and every later check is quick. The answer is the people from the other list that the set contains, sorted.

## Questions that lead there

1. If each friend of a needs a check against b's list, how many checks happen when both lists are long?
2. What does one membership check cost on a plain list?
3. Could the same lookup target be reused across many checks?
4. Which list is worth loading into a structure built for fast lookups?
5. Once the checks pass, what still has to happen before the answer is right?

## Traps

- **Assuming the lists are sorted.** Ask what a two-pointer walk does when the lists come in any order. Let them run `unsorted-friend-lists`.
- **Counting a person as their own friend.** Ask whether a or b can ever appear in the answer. Let them run `adjacent-pair-trap`.

## Prerequisites

- Lists and loops.
- Sets, and what a membership check costs on a set versus a list.
