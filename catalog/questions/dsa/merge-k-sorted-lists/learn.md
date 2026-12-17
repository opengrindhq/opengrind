## Pattern

Merge many sorted lists in rounds of pairs, so that each value is handled only a few times. This is divide and conquer, worked from the bottom up.

## Key insight

A node is walked once for every merge it takes part in. Folding the lists in one at a time puts the early nodes in almost every merge. Merging neighbours in rounds puts each node in one merge a round, and there are only about log k rounds.

## Questions that lead there

1. Show `question`. Where can the smallest value of all be?
2. Take only two of the lists. Which nodes do you need to compare to find the next value? What if the two fronts are equal? Show `two-lists`, then step through it.
3. What happens to the rest of a list when the other one runs out?
4. You can merge two lists now. What is the simplest way to merge all of them? Show `fold`, then step through it.
5. Look down the green boxes. How many merges walked past the first node, and did it ever move?
6. So what decides how often a node is walked? How could it take part in fewer merges?
7. Pair the lists up and merge each pair. How often was each node walked, and how many lists are left? Show `pairs`, and step through the first round.
8. What happens to the list with no partner?
9. How many rounds until one list is left? Step through the rest, and count the levels the first node climbs.

## Traps

- **Leaving out the list with no partner.** Ask: "Three lists, so one pair. Where does the third go?" Let them run `three-lists-third-matters`.
- **Merging only the first two lists.** Ask what the code does with a third list. The same test, `three-lists-third-matters`, catches it.
- **Dropping the rest of a list.** Ask what is left over when one list runs out. Let them run `two-lists`.
- **No lists, or only empty ones.** Ask what comes back when there is nothing to merge. Let them run `all-empty`.

## Prerequisites

- Linked lists, and changing a node's link.
- Walking two sorted lists side by side.
- Counting how many times a number can be halved before it reaches one.
