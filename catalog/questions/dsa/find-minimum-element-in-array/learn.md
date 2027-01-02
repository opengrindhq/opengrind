## Pattern

A running minimum: one pass over the array that keeps the smallest value read so far.

## Key insight

One lost comparison rules a value out for good. So after each step only one value is worth remembering, the smallest so far.

## Questions that lead there

1. Show `question`. If I point at one value, how could you check whether it is the smallest?
2. What would you do with no cleverness at all? Show `compare-each`, then step through it.
3. When 8 is tested, it is compared with 6. What did we already know about 6?
4. In what order of values does this way do the most work?
5. Start again. After reading only the first value, what is the smallest so far?
6. Read one more value. When does it change your answer, and when can you forget it?
7. Show `one-pass`, then step through it. Before each step, ask which value will be crossed out.
8. Can the smallest so far ever go up?
9. What if the new value is equal to the smallest so far?
10. When the array is over, why is the value you kept the answer?
11. Could any method skip reading a value and still be sure?

## Traps

- **Starting the smallest at zero.** Ask what the code returns when every value is positive. Let them run `example-1`: it returns 0, not 2.
- **Stopping one position early.** Ask which positions the loop reads. Let them run `min-at-end`: it returns 4, not 1.
- **Returning the position.** The question asks for the value. Let them run `example-4`: the answer is 1, not 4.

## Prerequisites

- Arrays and reading a value by its position.
- A loop with a condition that updates a variable.
