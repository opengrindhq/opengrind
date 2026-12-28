## Pattern

Turn a relation between pairs into an order: count each node's pairs, place the nodes with most pairs first, and let each node find its parent among the ones already placed.

## Key insight

An ancestor is paired with every other partner of the nodes below it, so it never has fewer pairs than they do. With most pairs first, ties aside, a node's earlier partners are its ancestors, and the last of them is its parent.

## Questions that lead there

1. Show `question`. What does the pair 4, 5 tell you, and what does it not tell you?
2. Why do both trees in the picture fit the same pairs?
3. Which nodes must the root be paired with? Show `counts`, then step through it.
4. In the second example, no node is paired with all the others. What is the answer, and why?
5. Suppose node 4 is above node 5. Take any other partner of 5. Is 4 paired with it too?
6. So which of the two can have more pairs? In what order would you place the nodes?
7. When a node is placed, where in the tree are its partners that came earlier? Which one is the parent? Show `attach`, then step through it.
8. Nodes 4 and 5 have the same number of pairs. What happens to the pairs if you swap them? Show `swap` once they have answered.
9. Is any tie enough for a second tree? Ask for a guess, then show `no-swap` and step through it.
10. Can the build finish and still be wrong? Show `extra-link`, and stop when 3 is placed. What is above it that shouldn't be?

## Traps

- **Trusting the build.** It gives every node a parent, even when no tree fits. Ask: "What is above node 3 now, and is each of those its pair?" Let them run `tangled-pairs`.
- **Checking only one way.** Every pair can be in the tree while the tree has a link no pair asks for. Ask what the ancestors of all nodes add up to. Let them run `tangled-pairs`.
- **Any tie means two trees.** A tie counts only between a parent and its child. Let them run `example-3`.
- **Hanging a node under its first earlier partner.** That is always the root, so chains come out flat. The parent is the last one. Let them run `example-1`.
- **Leaving the root out of the swap test.** The root can swap with its child too, when that is its only child. Let them run `single-pair`.

## Prerequisites

- Rooted trees: parent, ancestor and descendant.
- Sets, and a map from each node to its partners.
- Sorting by a count.
