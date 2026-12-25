## Pattern

Undo an XOR of two neighbours, one element at a time, starting from the element that is given.

## Key insight

Each encoded value holds two neighbours. XOR it with the one you know: the two copies cancel, and the other one is left. Each new element is the known one for the next encoded value.

## Questions that lead there

1. Show `question`. Which element of arr do you know, and which value of encoded was made from it?
2. You could guess the next element and check it. How many guesses might that take for 9,999 elements of up to 131,071?
3. What is a value XORed with itself? What is a value XORed with 0?
4. You know that 3 ^ ? = 2. How can you get the missing element without guessing?
5. Show `unlock` at its start. Which row has only one empty cell? Step once and ask what changed in the next row.
6. Step to the end of `unlock`. Did we ever have a choice?
7. Show `in-binary`, then step through it. What does a one in an encoded value say about the two neighbours? What does a zero say?
8. What does an encoded value of 0 tell you?

## Traps

- **XORing every encoded value with the first element.** Show the picture "Using the first element every time goes wrong" and ask why its first step is still right. Let them run `two-step-cascade`: the last element comes out as 2 instead of 0.
- **Starting the XORs from 0.** Ask what happens to first after it goes into the answer. Let them run `first-nonzero-trap`: both later elements are wrong. When first is 0 the bug doesn't show, as in `example-3`.
- **Returning too few elements.** Three encoded values join four elements. Let them run `min-size-zero`: one encoded value gives two elements.

## Prerequisites

- Bitwise XOR, and reading a small number in binary.
- Building a list in one loop.
