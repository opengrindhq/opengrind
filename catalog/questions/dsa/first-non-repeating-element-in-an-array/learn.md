## Pattern

Frequency counting with a hash map: count every value once, then read the list again and use the counts to answer.

## Key insight

You can't tell if a value repeats when you first read it, because a copy may come later. After one full pass its count is final. A second pass over the list, in order, finds the earliest value with a count of 1.

## Questions that lead there

1. Show `question`. How would you check whether the first value is somewhere else in the list?
2. Do that for every position, from the front. Show `count-again`, then step through it.
3. How many values does each step read? How many reads could that be for 100,000 values?
4. Two of the positions tried hold the same value. Did the second count tell us anything new?
5. So what would you like to know about every value before you choose one?
6. Can one pass collect that for all the values? The values go up to a billion, so where would you keep the counts?
7. Show `count-then-look` and step through the first pass. Why can't we answer as soon as a count is 1?
8. All the counts are final, and two values have a count of 1. How do you find the one that comes first? Step through the second pass.
9. What happens when no value has a count of 1? Show `none-left`, then step through it.

## Traps

- **Checking only the neighbours.** Ask what happens when the other copy of a value is far away. Let them run `far-repeat`.
- **Choosing during the first pass.** Ask whether a count of 1 can still change. Let them run `example-1`.
- **Reading the counts in value order.** Ask whether the question wants the smallest single value or the earliest one. Let them run `two-distinct`.
- **Removing a value when it repeats, and adding it back on the third copy.** Ask what their set holds after three equal values. Let them run `unique-last`.
- **Returning 0 when nothing is found.** Ask whether 0 could be a value in the list. Let them run `two-equal`.

## Prerequisites

- Reading a list from front to back.
- A hash map: storing a number under a key and looking it up again.
