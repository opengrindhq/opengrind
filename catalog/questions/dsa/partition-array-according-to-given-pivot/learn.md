## Pattern

A stable partition: one pass that puts each value in a list for its kind, then a join. Stable means values of one kind keep the order they had.

## Key insight

Only the order inside each kind matters. Add each value to the end of its kind's list as you read it, and that order is already right. Nothing has to be swapped or sorted.

## Questions that lead there

1. Show `question`. Compared with the pivot, what kinds of value are there, and which kind comes first?
2. In the list to return, why does 9 come before 8?
3. How would you pick out only the smaller values, in their order?
4. You could do that once for each kind. How many times does that read the list?
5. When you read one value, what tells you which block it belongs to? So how many reads do you need?
6. Where in its list should a new value go, so the order holds? Show `three-lists`, then step through it.
7. All the values are read. What is left to do?
8. Could you save the extra lists by swapping values within `nums`? Show `swap-trap`, then step through it. What happened to the 8?

## Traps

- **Swapping values into place.** Ask: "Where does the first larger value land, compared with the next one you find?" Let them run `swap-trap`.
- **Putting the equal values with the larger ones.** Ask where a copy of the pivot may sit. Let them run `equal-in-middle`.
- **Sorting the whole list.** Ask whether the values must be sorted, or only grouped. Let them run `falling`.

## Prerequisites

- Arrays and a single pass over them.
- Lists you can add to at the end, and join.
