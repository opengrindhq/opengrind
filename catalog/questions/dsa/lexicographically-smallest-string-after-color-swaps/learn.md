## Pattern

Greedy merge of two lists whose own order is fixed, always taking the smaller front.

## Key insight

Letters of one colour never pass each other. So only the first letter left of each colour can come next, and the smaller of those two is the right choice.

## Questions that lead there

1. Show `question`. Which neighbours can swap right now, and which can't?
2. Could `a` ever get in front of `c`? Why not?
3. What if we make only the swaps that put a smaller letter first? Show `helpful-swaps`, then step through it.
4. So which letters could ever stand at place 0? How many candidates is that?
5. Once place 0 is filled, which letters can reach place 1? Show `into-place`, then step through it. Ask for the two candidates before each step.
6. What does the search for a candidate cost when every letter has the same colour?
7. What never changes about the B letters, whatever we swap? So do we need to make the swaps at all?
8. Show `two-lists`, then step through it. Ask which front goes next, and why the other can wait.
9. Can the two fronts ever be the same letter?
10. What happens when one list runs out?

## Traps

- **Sorting the whole string.** Ask: "Can two letters of the same colour ever pass each other?" Let them run `same-colour-order`.
- **Making only the swaps that help.** A swap may have to make the string worse first. Let them run `worse-before-better`.
- **Dropping the rest of the longer list.** When one list is empty, the other still has letters. Let them run `repeats`, where only one list has any.

## Prerequisites

- Comparing two strings letter by letter from the left.
- Merging two lists with one position in each.
