## Pattern

Sort once, then binary search for where a prefix's matches begin.

## Key insight

In alphabetical order, the names that start with a prefix sit in one block. The block starts at the first name that is not smaller than the prefix. The answer is the first three names of that block, or all of them if there are fewer.

## Questions that lead there

1. Show `question`. What should the customer see after typing p?
2. How would you find those names with no cleverness at all? Show `check-all`, then step through it.
3. How many names does it read for each letter? What does it do again that never changes?
4. If the names were in alphabetical order, where would the ones starting with pl sit?
5. Can a name that starts with pl be smaller than pl itself? So which name does the block start at?
6. From the start, how many names do you read, and what tells you to stop? Show `block`, then step through it.
7. At ply, the search lands on quince. Why does that prove that nothing matches?
8. How do you find the start without reading from the top? Show `halve`, then step through the first search.
9. When the middle name is smaller than the prefix, what do you know about the names before it?
10. Where does the search end if every name is smaller than the prefix?

## Traps

- **First three in input order.** Ask which order the customer must see. Let them run `trap-input-order`.
- **Taking three names without checking them.** Ask what comes after bark when b is typed. Let them run `trap-unchecked-next`.
- **A name equal to the prefix.** Ask whether a starts with a. Let them run `short-name-first`.
- **Reading past the end of the list.** Ask where the search lands when every name is smaller than the prefix. Let them run `search-longer-than-names`.

## Prerequisites

- Sorting text and comparing two words alphabetically.
- Binary search for the first position that is not smaller than a key.
