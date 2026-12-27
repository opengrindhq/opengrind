## Pattern

Try every start and walk right, keeping the OR of the run so far. Stop at the first good run, and keep the shortest length.

## Key insight

Taking in a number never removes a one from an OR. So from a fixed start the OR never falls, and the first end that reaches k is the best one for that start.

## Questions that lead there

1. Show `question`. Which rows, next to each other, give an OR of at least 6?
2. How would you find the shortest good run with no cleverness at all?
3. You know the OR of a run. The run takes in one more number. How do you get the new OR?
4. Can the OR go down when you take in a number? Show `grow`, and step to the first green OR.
5. Why can the walk stop there? What do we know about the crossed-out rows?
6. We have a good run of length 3. Can we return it?
7. A new start begins. What must the OR be before it takes in anything? Step on to the end.
8. Show `every-start`, then step through it. Why does each row need only one green cell?
9. What does it mean when a whole row is grey?
10. How many steps is that at most for 50 values?

## Traps

- **Returning the first good run.** Ask: "Could a later start give a shorter one?" Let them run `example-4`.
- **Not starting the OR again.** Ask what the OR holds when the second walk begins. Let them run `example-4`.
- **Taking a value out with XOR.** Show the picture of taking a value back out with XOR, and ask which row still has the red one. Let them run `trap-shared-bit`.
- **Asking for every binary one that k has.** Ask: "Is 4 at least 3?" Let them run `example-1`.
- **Adding instead of OR-ing.** Ask: "What is 50 OR 50, and what is 50 plus 50?" Let them run `value-limits-no`.

## Prerequisites

- Bitwise OR, and reading a small number in binary.
- Two nested loops over a list.
