## Pattern

Dynamic programming on a tree: settle the children first, and have each node hand its parent two totals.

## Key insight

A chest is joined only to its parent and its children. So a parent needs two numbers from each child: the most gold from the child's subtree if the child is opened, and the most if it is skipped. An opened chest adds its children's skipped totals. A skipped chest adds the larger total of each child.

## Questions that lead there

1. Show `question`. If you open the root, which chests are shut?
2. Is it safe to open the richest chest first? Try a root of 10 with two children of 9.
3. What are the two choices at one chest, and where do you go on from after each? Show `choices`, then step through it.
4. Which boxes in that picture were worked out twice?
5. Show `two-answers`. If the root is opened, what do you need to know about each child? What if it is skipped?
6. So how many numbers should a child hand up, and what does each one mean?
7. How do you work out a chest's two numbers from its children's? Show `totals`, then step through it.
8. Why must both children be settled before their parent?
9. Chest 8 gives more when it is opened. Why hand up its skipped total too?
10. Which of the root's two numbers is the answer?
11. Must a skipped chest's children both be opened? Show `forced`, then step through it.

## Traps

- **Opening the richest chest first.** Ask what that chest shuts. Let them run `richest-root-trap`.
- **Forcing the children open when a chest is skipped.** Ask whether two chests in a row can both be skipped. Let them run `skip-children-trap`.
- **Adding up every other level.** The best plan can skip two levels in one branch and not in another. Let them run `skip-children-trap`.
- **Returning only the root's opened total.** Ask what happens when the root is best skipped. Let them run `richest-root-trap`.

## Prerequisites

- Recursion over a binary tree, with a missing child as the base case.
- Returning two values from one call.
