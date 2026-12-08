## Pattern

Read a tree's listing left to right and track one running number: the places still waiting to be filled.

## Key insight

In a preorder listing, every real value takes one place and opens two more for its children, and every `#` takes one place. A listing is valid when no item arrives with zero places waiting, and the count is exactly zero at the end.

## Questions that lead there

1. Write a short listing by hand, such as one value with two empty children. Which items fill places, and which ones create places?
2. Each real value has two children. How many places does it create, and how many does its own token use up?
3. What does it mean if an item arrives and no place is waiting for it?
4. What must be true when the listing ends?
5. Can one number, updated once per item, tell you both of those things?

## Traps

- **Counting the hashes.** The numbers can match and the order still be wrong. Ask: "Does it matter where the hashes sit?" Let them run `count-trap`.
- **Checking only the end.** The count can hit zero early and rise again. Ask what should happen when a tree is already complete. Let them run `dip-to-zero`.
- **Starting from nothing.** A single `#` is a valid tree with one empty place. Ask how many places exist before the first item. Let them run `lone-null`.

## Prerequisites

- Splitting a string on a separator.
- Keeping a running count while reading a list once.
- The idea of a binary tree's children and its preorder order.
