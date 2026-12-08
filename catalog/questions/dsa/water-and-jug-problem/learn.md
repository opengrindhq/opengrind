## Pattern

Work out which amounts a set of rules can produce, then check the limits the rules impose.

## Key insight

Each move adds or removes a whole capacity, so the water in the jugs always changes in steps that are multiples of the common factor of the two capacities. Those steps reach every multiple up to the total capacity, so only two checks decide the answer.

## Questions that lead there

1. Try two small jugs by hand. Which amounts can you measure?
2. What is the smallest step that any move can change the water by?
3. Can the two jugs ever hold more than their two capacities added together?
4. How does the largest common factor of x and y relate to those steps?
5. Can you decide the answer without trying every move?

## Traps

- **Checking only the common factor.** Ask: "Can two even-sized jugs ever hold an odd amount?" Let them run `gcd-trap`.
- **Checking only the total.** Ask: "What is the most the two jugs can hold together?" Let them run `over-capacity`.

## Prerequisites

- Euclid's method for finding the largest common factor of two numbers.
- Breadth-first search over a set of states, for checking the answer by brute force.
