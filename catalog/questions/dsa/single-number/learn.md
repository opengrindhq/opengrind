## Pattern

Every value comes twice except one. Fold them all into one running number with an operation that undoes itself, and only the value without a twin is left.

## Key insight

Exclusive-or flips the bits of `result` where the value has a one. The second copy of a value flips the same bits back, wherever it sits in the list.

## Questions that lead there

1. Show `question`. How would you find the single value if memory were free?
2. A set could drop a value on its second visit. How big can that set get on a long list?
3. So what should the second copy of a value do to whatever you are keeping?
4. Suppose you keep one number, and a value flips some of its bits. What happens if the same bits are flipped again?
5. Which bits should a value flip, so that folding it into 0 gives the value itself?
6. Show `flip-bits`, then step through it up to the first crossed-out pair. A 5 came between the two 3s. Why do the 3s still cancel?
7. Step to the end. Which row is not crossed out, and why does `result` hold exactly its bits?
8. Does the code ever need to know whether a value is a first or a second copy?

## Traps

- **Assuming pairs sit next to each other.** Ask what happens when a 9 separates the two 4s. Let them run `far-apart`.
- **Worrying about zero.** Ask which bits a zero flips, and what is left when zero is the single value. Let them run `zero-between`.
- **Starting the running number at a number other than 0.** Ask: "What would undo the bits it started with?" Let them run `example-3`.
- **Treating negatives apart.** A negative number is a row of bits too, so its two copies cancel the same way. Let them run `negative-pair`.

## Prerequisites

- Numbers in binary.
- Updating one running value in a single pass over a list.
