## Pattern

One pass over neighbouring pairs, remembering in two flags what has already happened.

## Key insight

A climb rules out "never climbs", and a drop rules out "never drops". A level step rules out nothing. The list is monotonic unless both have been ruled out.

## Questions that lead there

1. Show `question`. Which steps go down, which stay level, and does any go up?
2. How would you check only that a list never drops? How would you use that idea twice to answer the question?
3. Both checks compare the same neighbours. What could one walk write down to answer both?
4. Look at the first pair, 10 and 10. What does it tell you about the direction?
5. What does one drop rule out? Can a later pair undo that? Show `one-left`, then step through it.
6. What do you know about the list if the walk ends and one shape is still standing?
7. Now try 3, 8, 5, 9. When can you stop, and why is that safe? Show `none-left`, then step through it.
8. What does your code return for a list with one value?

## Traps

- **Equal neighbours counted as a break.** Ask: "Does a level step break either shape?" Let them run `flat-steps-trap`.
- **Checking only one direction.** Ask what the check returns for a list that only falls. Let them run `falling-trap`.
- **Reading the direction from the first pair.** Ask: "What if the first two values are equal?" Let them run `example-1`.
- **Comparing each step only with the one before it.** Ask: "What if a level step sits between the climb and the drop?" Let them run `tail-break`.

## Prerequisites

- Looping over a list and comparing neighbours.
- Using a variable that is true or false.
