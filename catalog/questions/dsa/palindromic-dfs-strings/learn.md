## Pattern

Turn a tree into one line in which every subtree is an unbroken block. A question about every subtree becomes a question about blocks of one string.

## Key insight

Write each node after its children. Then a node's string is the block of the line that ends at the node, and its length is the size of the subtree. One scan finds how far the line matches around every middle, so each block is checked with one look at its middle.

## Questions that lead there

1. Show `question`. What is the string of node 2? And of node 0?
2. How would you answer this with no cleverness at all? Show `walk-each`, then step through it.
3. In a chain of 100,000 nodes, how many times is the deepest letter read?
4. Look at the string of node 0. Where in it are the strings of nodes 1 and 2?
5. So how many strings do we need to write down? Where does a node stand, compared with its children?
6. Show `fill-line`, then step through it. Why is the child with the highest number written into the line first?
7. Where does a node's block end? What tells you where it starts? Show `blocks`, then step through it.
8. Now we have many blocks of one line. Where would you stand in a block to check whether it is a palindrome?
9. Where is the middle of a block of two letters? What could we add to the line so that it has one?
10. Show `scan` up to index 5. Which letters around index 5 did we already know about?
11. Step on to index 6. Why do we know its radius before comparing anything?
12. Which one number tells you whether a node's block is a palindrome? Show `lookup`, then step through it.

## Traps

- **Writing a node's letter before its children's.** Ask which letter ends the string. Let them run `trap-root-letter`.
- **Taking the children from highest to lowest.** The block comes out in the wrong order. Let them run `example-4`.
- **Leaving out the separators.** Ask where the middle of a two-letter block is. Let them run `pair-different`.
- **Finding the start of a block one place too early.** Ask how many places there are from the start to the end, counting both. Let them run `example-3`.
- **Copying the mirror's radius without a limit.** Ask what the mirror knows about letters past the brace. Let them run `large-random-tree`.
- **Walking every subtree again.** Right, but too slow. Let them run `large-chain`.

## Prerequisites

- Trees given as a list of parents.
- A walk of a tree with a stack.
- Growing a palindrome from its middle.
