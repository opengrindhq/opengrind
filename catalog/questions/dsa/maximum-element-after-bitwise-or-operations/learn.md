## Pattern

A running OR carried from left to right, one for the even indices and one for the odd.

## Key insight

Working left to right, the element two places back has already collected everything it can. One more OR passes all of it on.

## Questions that lead there

1. Show `question`. What is 4 OR 2? Work it out from the bits.
2. Can an OR ever make a value smaller? So is there ever a reason to skip an operation?
3. Which index can index 4 take in directly? What could that index have taken in before?
4. Which indices can index 4 never get anything from?
5. How would you find the best value of every index with no cleverness at all? Show `collect-afresh`, then step through it.
6. Compare the rows of index 2 and index 4. What was done twice?
7. Show `two-chains` one stage at a time. In which order should the operations go?
8. So what is the least you need to remember as you walk along? Show `one-walk`, then step through it.
9. Why do you need two running values and not one?
10. What goes wrong if each element uses the original value two places back? Show `one-hop-only`, then step through it.

## Traps

- **Stopping after one hop.** ORing with the original value two places back loses the rest of the chain. Let them run `chain-trap`.
- **One running OR for the whole array.** It mixes even and odd indices. `example-1` then gives 15, and no element can hold that.
- **Checking only the last element.** The other chain may end higher. Let them run `example-1`: the last element reaches 7, but index 3 reaches 9.
- **Leaving out short arrays.** With one or two elements there is nothing to operate on. Let them run `two-elements` if their loop starts at index 2 with nothing kept before it.

## Prerequisites

- Reading a small number in binary, and bitwise OR.
- A running value over an array, such as a running maximum.
