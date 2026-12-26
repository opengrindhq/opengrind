## Pattern

Dynamic programming over values, smallest first. Count the trees with each value on top, and reuse the counts of smaller values.

## Key insight

Once the left child is chosen, one division gives the only right child that fits. The pair adds the two children's counts multiplied. Both children are smaller than their parent, so in sorted order their counts are ready.

## Questions that lead there

1. Show `question`. Why does 6 have three trees and not two?
2. Can one tree have two different values on top? So how could you split up the count?
3. Put 12 on top, with 2 on the left and 6 on the right. How many trees is that? Let them answer, then show `one-pair`.
4. Why do the two counts multiply, and not add?
5. Which values could be a child of 12? Could a child be larger than its parent?
6. So in what order would you count the values?
7. Show `every-pair`, then step through it. How many cells were tried for each value, and how many were green?
8. If 2 is on the left under 12, what must be on the right? Do you have to search for it?
9. Show `divide`, then step through it. What happens when 3 is tried under 12?
10. Where does the swapped pair get counted? What would skipping it lose? Show `one-order`.
11. Can both children hold the same value? Show `no-square`.

## Traps

- **Counting each pair once.** Ask: "Is the tree with 2 on the left the same as the one with 2 on the right?" Let them run `unordered-trap`.
- **Skipping a value paired with itself.** Ask: "Can 36 have two 6s as children?" Let them run `square-of-six`.
- **Trusting the order of the list.** Ask: "What if 10 comes before 2 and 5?" Let them run `order-trap`.
- **Forgetting the modulus.** Ask: "How large can the count get with 1,000 values?" Let them run `five-smooth-values`.

## Prerequisites

- What a binary tree is, and what its left and right children are.
- A hash map, and looking a value up in it.
- Multiplying counts for choices that do not affect each other.
- Keeping a count modulo a number as you go, and why multiplying two large counts needs 64 bits.
