## Pattern

A greedy pass that keeps the fewest and the most brackets that can be open, instead of trying each choice.

## Key insight

A free bracket moves the open count down one or up one. So the counts some choice can reach form a block, once the counts a row can't hold, odd or even, are left out. Its two ends, `low` and `high`, say all there is to know. A count below zero has failed, so `low` goes back to zero. If `high` drops below zero, every choice has failed. With an even length, the answer is true when `low` ends at zero.

## Questions that lead there

1. Show `question`. How would you check the string if every bracket were locked?
2. A free bracket can go either way. If two choices leave the same open count, does it matter which one we follow from there?
3. Which counts can be reached after each bracket? Show `every-count`, then step through it.
4. Why does a row never hold both an odd and an even count?
5. How large can the set get, and what does each bracket cost then?
6. How many numbers do you need to remember a row? Show `two-ends`, then step through it.
7. What does a count of -1 mean, and why can we put `low` back to zero?
8. No step fails, but the answer is no. What does the last row look like? Show `still-open`.
9. When can you stop early with a no? Show `wrong-order`.
10. What goes wrong at the end if the length is odd?

## Traps

- **Counting without order.** Ask whether the place of a locked bracket matters. Let them run `order-trap`.
- **Tracking only the most.** Ask whether a free bracket can close as well as open. Let them run `free-pair`.
- **Letting low stay below zero.** Ask what a later `(` would do to a count of -1. Let them run `locked-end`.
- **Never checking low at the end.** Ask what is left open after the last bracket. Let them run `example-3`.
- **No check for an odd length.** Ask what a single bracket can pair with. Let them run `lone-bracket`.

## Prerequisites

- Checking a string of one kind of bracket with a single count.
- Saying whether a number is odd or even after a run of steps of one.
