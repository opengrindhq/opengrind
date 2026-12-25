## Pattern

Greedy grouping: sort the values, then cut them into groups of three from the smallest up.

## Key insight

The smallest value left must be in some group. Its group is narrowest with the two next smallest values, and taking them never spoils the rest. After sorting, those three always stand side by side.

## Questions that lead there

1. Show `question`. Which two numbers decide whether a group fits?
2. Which group is easiest to reason about first? What do you know about the smallest value?
3. Which two values would you put with it, to keep its group's span as small as you can?
4. Someone has a split that works, but it groups the smallest value differently. Show `trade` one stage at a time. Why does the value that leaves still fit in its new group?
5. With that group set aside, what is the question about the values left?
6. What could you do once, at the start, so you never search for the next group?
7. Show `cut`, then step through it. How far apart were the first three values in the order given?
8. What should happen when a group is too wide? Show `too-wide`, then step through it. Could another split still work?
9. Would it be enough to compare each value with the next one? Show `gaps`, then step through it.

## Traps

- **Cutting in the order given.** Ask: "Are values that are close in size also close together in the list?" Let them run `unsorted-trap`.
- **Checking only the gaps.** Ask: "Can two small gaps make one wide group?" Let them run `neighbour-gap-trap`.
- **Refusing a span equal to k.** Ask: "Does 'at most k' allow exactly k?" Let them run `one-group`.
- **Returning the groups made so far.** Ask: "If the last group is too wide, are the earlier ones an answer?" Let them run `lonely-nine`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list three positions at a time.
- Saying why a greedy choice is safe, at least informally.
