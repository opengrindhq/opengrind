## Pattern

Neighbouring items give ordering facts, and the question is whether the facts can all hold at once, and one order that holds them.

## Key insight

Each neighbouring pair says one letter comes before another. Those facts form arrows. An order exists exactly when the arrows have no loop, and an order is found by placing letters with nothing pointing into them.

## Questions that lead there

1. For two neighbouring words, where do you learn something about the alphabet?
2. What does a loop of such facts say about any order you might try?
3. Which letters can go first, and what happens to the others once they are placed?
4. What can go wrong when one word is the start of the word before it?
5. If the same fact comes up twice, how should you count it?

## Traps

- **Missing the prefix case.** A word that starts with the word before it makes the answer empty. Let them run `prefix-trap`.
- **Recording a pair backwards.** Let them run `reverse-trap`.
- **Returning a partial order.** A loop must give an empty answer. Let them run `small-cycle`.

## Prerequisites

- Comparing two strings letter by letter.
- Storing a graph of arrows, and walking it.
- Counting how many arrows point into each node.
