## Pattern

Find the fewest steps across a graph whose nodes are strings and whose edges are one-letter changes, limited to a set of allowed nodes.

## Key insight

Explore one level of mutations at a time. The first level that contains the end gene gives the fewest mutations. Remember each gene you reach, so you never walk the same gene twice.

## Questions that lead there

1. From one gene, how many genes are one change away?
2. Does the order you try the changes in change the answer?
3. If one change leads to a dead end, what should you do with the others?
4. Which genes are you allowed to stand on, and is the start gene one of them?
5. How would you find all genes that are one step away, then two steps away, and so on?

## Traps

- **Taking the first change that works.** Ask: "What if that change is a detour?" Let them run `greedy-trap`.
- **Requiring the start gene in the bank.** Ask: "Does the statement say the start has to be in the bank?" Let them run `start-outside-bank`.
- **Counting a change of two letters as one mutation.** Ask: "Does a gene that differs in two places count as one step away?" Let them run `two-letters-apart`.
- **Forgetting the answer when the genes are equal.** Ask: "How many mutations separate a gene from itself?" Let them run `same-start-and-end`.

## Prerequisites

- Strings and character positions.
- A queue, and a breadth-first search on a graph.
