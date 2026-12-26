## Pattern

Membership lookup: put one list in a set, then ask the set about each item of the other list.

## Key insight

Finding out whether someone is on a list can take a scan of the whole list. A set answers the same question in about one step. Build it once from the friends of `b`, ask it about each friend of `a`, and sort the people it holds.

## Questions that lead there

1. Show `question`. Which people have a line to both 0 and 1?
2. With only the two friend lists, how would you check whether one friend of `a` is also a friend of `b`?
3. Show `scan`, then step through it. How many comparisons did it take to learn that 3 isn't shared?
4. With 50,000 friends on each list, how many comparisons could that be?
5. Every scan reads the same list. What could you build from it once, so that each check is quick?
6. Show `lookup`, then step through it. Why is 1 not in the set, even though 0 and 1 are friends?
7. The set says yes to 2. How does the picture show that 2 belongs in the answer?
8. Once every friend of `a` has been asked about, could anyone be missing?
9. The lists come in no particular order. What still has to happen before you return?
10. Show `sorted-walk`, then step through it. Which step loses the shared friend, and why?

## Traps

- **Treating the lists as sorted.** Ask: "When 2 is dropped, who is still to come in the other list?" Let them run `unsorted-friend-lists`.
- **Forgetting to sort the answer.** Ask: "In what order do you find the shared friends?" Let them run `unsorted-multi-answer`.
- **Counting a person as their own friend.** Ask: "If a and b are friends, is either of them a friend of both?" Let them run `adjacent-pair-trap`.
- **Scanning a long list for every friend.** Ask: "What does it cost to learn that someone isn't there?" Let them run `large-disjoint` in Python.

## Prerequisites

- Lists, and a single pass over one.
- What a set is, and that checking whether it holds something is quick.
