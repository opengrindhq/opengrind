## Pattern

Splitting a linked list into two chains in one walk, where one chain grows at the back and the other at the front.

## Key insight

Adding at the back keeps the order you met the nodes in, and adding at the front reverses it. So put each odd-index node at the front of its chain, and the reversal costs no extra walk.

## Questions that lead there

1. Show `question`. What decides whether a node is blue or orange: its value or its index?
2. Which group is easy, and which one is hard in a list you can only walk forwards?
3. If you could use an array, how would you do it? What would that cost?
4. Walk the list once and add each node to the back of one of two chains. Show `append`, then step through it. Which chain comes out wrong, and how?
5. Look at 80 and 20 in the odd chain. Which one was met later, and which must come first in the answer?
6. So where should each new odd node go? Show `push-front`, then step through it.
7. Show `links` at its start. When you rewrite the link out of 80, what could you lose? What do you save first?
8. Step on through `links`. Which way do the lower row's arrows point, and what does that mean?
9. The walk is over and you have two chains. Which one link is left to write? What does the last even node point at without it?

## Traps

- **Keeping the odd nodes in the order they were met.** Ask which odd node must come first in the answer. Let them run `rising-eight`, then show the picture append.
- **Rewriting a link before saving the next node.** Ask how the walk gets past the first odd node. Let them run `three-nodes`: the last node is lost.
- **Forgetting to join the chains.** It goes unnoticed on `falling-six`, because with an even count the last even node already points at the right node. Let them run `example-1`, which has an odd count.
- **Counting from 1.** Then the two groups swap places. Let them run `three-nodes`.

## Prerequisites

- Walking a singly linked list and rewriting its links.
- Knowing that a node can be reached only through a link or a variable that points at it.
