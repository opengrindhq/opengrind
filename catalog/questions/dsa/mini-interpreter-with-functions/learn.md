## Pattern

Recursive descent: one routine for each rank of operator, each asking the next one for its parts. A call reads a stored body with the same routines and a new map of names.

## Key insight

A number may join a sum only when no `*` can still claim it, so the sum waits while the product is built. A call works the same way: it waits for its arguments, then for its body, and becomes one number.

## Questions that lead there

1. Show `question`. Which line can you work out first, and what do you need for it?
2. When you read a definition, can you work out its body? Why not? Show `kept`, then step through it.
3. In `2 + 3 * 4 - 5 * 2`, you have read `2 + 3`. Is it safe to add them?
4. What do you need to see before the 3 may join the sum? Show `waits`, then step through it.
5. Which routine adds, and which one multiplies? What does each ask the other for?
6. What should happen at `10 - 3 - 2 - 1`: which minus goes first? Show `right-first` and find the step that goes wrong.
7. A name has a `(` after it. What has to be a number before its body can run? Show `arguments`, then step through it.
8. While `twice` runs, where is the `x` of `mix`? Show `own-names`, then step through it.
9. What does a bracket need that you don't have already?

## Traps

- **Taking the whole rest of the line after a minus.** 10 - 3 - 2 - 1 gives 8 and not 4. Let them run `minus-chain`, then step through the picture of the wrong version.
- **Treating times like plus and minus.** Adding 2 and 3 first gives 30 on `product-first`, where the answer is 4.
- **One map of names for every call.** On `same-name`, the call to twice overwrites the x of mix, and the answer comes out as 5 and not 7.
- **Looking the name up before looking for a bracket.** In the body of mix, twice is a parameter too. On `same-name` the call is read as the number 5, and the rest of the line is lost.
- **Reading any name that is a function as a call.** On `example-3`, f is a parameter inside g, with no bracket after it. This version looks for arguments that aren't there and fails.
- **Letting a minus in front take a whole sum.** -v + 10 must be (-v) + 10. On `example-2` this mistake gives 35 and not -25.

## Prerequisites

- Functions that call themselves or each other.
- Maps from names to values.
- The order of `*`, `+` and `-` in arithmetic.
