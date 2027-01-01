## Pattern

Greedy choice at each centre: fix the centre, then take its largest positive neighbours, up to `k` of them.

## Key insight

A neighbour changes the sum by its own value, whatever else the star takes. So at a fixed centre, only positive neighbours help, and the largest help most.

## Questions that lead there

1. Show `question`. Pick a centre. What is the smallest star it can have?
2. How would you find the best star with no cleverness at all? Show `every-choice`, then step through it.
3. Centre 1 has three neighbours and already makes seven stars. What happens with 30 neighbours?
4. At centre 1, how much does the neighbour worth 9 add? Does that depend on who else is in the star?
5. So which neighbours can never help?
6. Centre 1 has three helpful neighbours and two edges. Which one do you leave out, and why?
7. Centre 3 has two neighbours and two edges. Should it use both? Show `best-neighbours`, then step through it.
8. Does the choice at one centre change the choice at another? So how do you get the answer for the whole graph?
9. What does sorting every node's list cost when one node is joined to all the others?

## Traps

- **Filling all k edges.** Ask: "Does this neighbour raise the sum?" Let them run `sign-trap`, then show the picture of the wrong idea.
- **Taking neighbours in the order they are listed.** Ask what changes if the edges are shuffled. Let them run `order-trap`.
- **Storing each edge at one end only.** Ask: "Can node b be the centre too?" Let them run `path-middle`.
- **Starting the best sum at 0.** Ask for the best star when every value is negative. Let them run `all-negative-path`.
- **Skipping nodes with no edges.** Such a node is a star too. Let them run `lone-negative`.

## Prerequisites

- Storing a graph as a list of neighbours for each node.
- Sorting from largest to smallest.
