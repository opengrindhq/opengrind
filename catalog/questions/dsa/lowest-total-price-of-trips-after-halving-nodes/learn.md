## Pattern

Dynamic programming on a tree, from the leaves up: each node hands its parent two totals, one for each choice it can make. The trips are first turned into one cost per node.

## Key insight

A node adds its price times the number of trips through it, so the trips can be counted once and forgotten. After that, a node limits the part below it in one way only: if it is halved, its children must pay full price.

## Questions that lead there

1. Show `question`. What does the trip from 0 to 2 pay with nothing halved? Which nodes would you halve?
2. If two trips pass through a node, how much does halving that node save?
3. So what do you need to know about each node before you choose? Show `count-trips`, then step through it.
4. Every node now has a cost. What is the first quick rule you would try? Show `busiest-first`, then step through it. What did node 1 block?
5. Hang the tree from node 0 and look at node 1. What can the rest of the tree change about the part below it?
6. If node 1 is halved, what must its children do? And if it pays full price?
7. So how many totals must each node hand to its parent?
8. Which nodes must be finished before node 1?
9. Show `two-totals`, then step through it. Before each step that adds a child, ask for both sums.
10. Halving node 1 gives 26 and leaving it gives 28. Why do we keep the 28?

## Traps

- **Halving the costliest node first.** Ask what the middle node blocks. Let them run `middle-blocks-both-ends`.
- **Settling on the smaller total at each node.** Ask: "What if the parent wants to be halved?" Let them run `example-4`.
- **Letting a halved node have a halved child.** Ask what the edge between them forbids. Let them run `example-1`.
- **Leaving out one end of a trip.** Ask what a trip from a node to itself pays. Let them run `one-trip-one-node`.
- **Choosing by price alone.** A high price on a node no trip visits saves nothing. Ask what matters besides the price.

## Prerequisites

- Turning a list of edges into a list of neighbours for each node.
- Searching a tree from one node and following the way back.
- Walking a tree with a stack, parents before children.
