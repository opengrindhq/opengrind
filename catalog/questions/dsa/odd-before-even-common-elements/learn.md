## Pattern

Two pointers moving forward, one through each sorted list, as in the merge step of merge sort. Then two passes over the matches to put odd before even.

## Key insight

When the two front values differ, the smaller one has no partner: everything left in the other list is bigger. When they are equal, the two nodes are a pair, and both are used up.

## Questions that lead there

1. Show `question`. Which values are in both lists, and what order do we return them in?
2. How would you find the common values with no cleverness at all? How many comparisons is that for 100,000 nodes in each list?
3. What were we told about the lists that this never uses?
4. Look at the two front values, 1 and 2. Could the 1 match anything in `list2`? Why not?
5. So what can you do with the 1, and what do you compare next? Show `walk`, then step through it. Ask before each step which node goes.
6. When the two values are equal, which of the two should move on?
7. What goes wrong if only one moves? Show `one-side`, then step through it.
8. Now `list1` has three 2s and `list2` has two. How many should we keep, and what happens to the third? Show `repeats`, then step through it.
9. The matches come out in order, with odd and even mixed. Do we need to sort again? Show `regroup`, then step through it.
10. How many steps can the whole walk take, at most?

## Traps

- **Moving only one side after a match.** Ask: "How many nodes of the second list has this match used?" Let them run `repeat-in-first-trap`.
- **Moving both sides when the values differ.** Ask whether the bigger value could still have a match ahead. Let them run `odd-at-end`.
- **Keeping each common value once.** Ask how many times a value is kept when both lists repeat it. Let them run `repeats-both`.
- **Linking the even values first.** Ask which group the task puts in front. Let them run `example-1`.
- **Returning the spare node.** Ask what value the first returned node should hold. Let them run `single-match`.

## Prerequisites

- Walking a linked list, and adding a node at its end.
- What it means for a list to be sorted, with repeated values allowed.
- Telling odd from even with the remainder after dividing by two.
