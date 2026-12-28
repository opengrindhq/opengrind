## Pattern

A depth-first search over nested subtrees: walk up one line of the tree, and carry the collected set and the first missing number along.

## Key insight

Only a family with gene 1 can have an answer above 1. Those families lie on one line from the holder of 1 to the root, each inside the next. So one set that only grows, and one count that only goes up, answer them all.

## Questions that lead there

1. Show `question`. Which genes does the tinted family hold, and what is its first missing number?
2. How would you answer one person with no cleverness? Show `every-family`, then step through it.
3. The tree has 8 people. How many genes did we collect in all? What would a chain of 100,000 people cost?
4. Look at the answers that came out as 1. What do those four families have in common?
5. How many people can hold gene 1? Whose families is that person in? Show `line`, one stage at a time.
6. Stand on the holder of 1 and go one step up. Which genes are new, and which do you already have?
7. Can a number that was present go missing further up? So where should the count start at each step?
8. Now show `climb`, then step through it. Why does the pointer jump from 2 to 6 when only one gene joins?
9. How often does each person join the set? How far can the count move in total?

## Traps

- **Adding only the genes on the line.** Show the line-only picture and ask who else is in the root's family. Let them run `other-branch-trap`.
- **No holder of 1.** Ask what the walk starts from if nobody has it. Let them run `no-one-holds-one`.
- **Collecting the whole family again at each step up.** The answers are right, but nothing was saved. Let them run `long-chain-large`.
- **Starting the count at 0.** Zero is not a gene, so the count never moves. Let them run `two-people`.
- **Counting again from 1 at each step.** The answers are right. Ask what the count passes over a second time.

## Prerequisites

- Trees given as a list of parents, and turning that into lists of children.
- Visiting everyone below a node with a stack or recursion.
- Sets, and checking whether a value is in one.
