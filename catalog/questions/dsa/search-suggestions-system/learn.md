## Pattern

Sorted data keeps every match for one prefix in a single run. Find where the run starts, then read at most three names from it.

## Key insight

In alphabetical order, every product that starts with a prefix sits in one block. The block begins at the first product that is not smaller than the prefix. The answer is the first three names of that block.

## Questions that lead there

1. How many products do you check for the first letter alone? For the whole word?
2. If the names were alphabetical, where would the ones starting with "pe" sit?
3. Once you find the first one, how many do you need to read?
4. How do you know when the block is over?
5. What does a search cost compared with a full pass?

## Traps

- **First three in input order.** Ask whether "alphabetical" is the rule. Let them run `trap-input-order`.
- **Reading past the end of the matches.** Ask what happens when only one name matches. Let them run `trap-unchecked-next`.
- **A name equal to the prefix.** Ask whether "a" starts with "a". Let them run `short-name-first`.

## Prerequisites

- Sorting strings and comparing them alphabetically.
- Binary search for the first position that is not smaller than a key.
