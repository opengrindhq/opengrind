## Pattern

Frequency counting: keep a count for each value in an array, then keep the values whose count equals the number of lists.

## Key insight

A list never repeats a value, so it adds at most one to that value's count. The count reaches the number of lists only when every list holds the value.

## Questions that lead there

1. Show `question`. Is 5 in the answer? What did you look at to decide?
2. How would you find the answer with no cleverness, starting from the first list?
3. How many times does that way read the second list? What does it cost when the first list has 500 values and the others hold 500 more?
4. Suppose you may read each list only once. What would you store about a value as you go?
5. How much can one list add to a value's count? Which line of the statement tells you?
6. Show `keep-up`, then step through it. Before the second step, ask which values will stay green.
7. After two lists, 5 has a count of 1. Can the third list bring it back? Why not?
8. When every list is read, which counts do you keep?
9. In what order do you go through the values, so that the answer needs no sort?

## Traps

- **Keeping values that two lists hold.** Show the picture named two-is-not-all, then step through it. Ask: "How many lists are there, and how many hold 7?" Let them run `value-in-two-of-three`.
- **Stopping after the first two lists.** Ask: "What can the third list do to a value the first two share?" Let them run `third-list-blocks`.
- **Making the array one slot too short.** Ask: "Which index does the value 1000 need?" Let them run `values-at-limits`. In C++ it may pass by luck, so check the index by hand.
- **Returning the values in the order they were met.** Ask: "What order does the statement want?" Let them run `single-list`.

## Prerequisites

- Lists, and a loop inside a loop.
- Using a value as an index into an array.
