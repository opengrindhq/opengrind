## Pattern

A post-order walk that gives every subtree a number, built from its children's numbers, with a hash map to look the numbers up.

## Key insight

Two subtrees match when their top values are equal, their left sides match and their right sides match. So once the children have numbers, one short key settles the parent. Equal keys mean equal subtrees, and nothing below is walked again.

## Questions that lead there

1. Show `question`. Which pieces of this tree occur more than once?
2. What has to be true for two subtrees to be the same?
3. How would you find the repeats with no cleverness at all? Show `every-pair`, then step through it.
4. Why does the last node that holds 20 match neither of the others?
5. How many pairs is that for 5,000 nodes? What work is done again and again?
6. Suppose you already knew which children match. What would be left to check for two parents?
7. So what could stand for a whole subtree, and what stands for a missing child?
8. Which must get its number first, a node or its children? Show `numbering`, then step through it.
9. When is a node added to the answer, and what happens at the third copy?
10. What if each subtree were just written out as its values, top first? Show `no-marks`, then step through it.

## Traps

- **Matching only the first level.** Two subtrees can agree on the top value and both children, and still differ lower down. Let them run `deep-differs`.
- **Writing nothing for a missing child.** A list of values can't say which side a child is on. Let them run `trap-shapes`.
- **Reporting every copy after the first.** A subtree that occurs three times is one answer, not two. Let them run `zero-one-fork`.

## Prerequisites

- Recursion over a binary tree, using what each call returns.
- Hash maps, for looking up a key and for counting.
