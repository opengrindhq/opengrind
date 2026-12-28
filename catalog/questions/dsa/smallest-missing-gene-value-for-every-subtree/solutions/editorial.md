## Collect every family

One family is easy. Collect its genes, then count up from 1 until a number is missing. The hard part is that there are 100,000 families, and they overlap.

The simplest way ignores the overlap. For each person, walk through everyone below them and put each gene in a set, a store that answers "is this value here?" at once.

The picture below does this for the fourth example, one person at a time. Watch the row of costs at the bottom.

<figure data-figure="every-family"></figure>

Every answer is right, because every family is collected in full. But 8 people took 24 genes to collect. A person deep in the tree is collected again for everyone above them. In a chain of 100,000 people that is about 5 billion genes. The time is O(n²) and the space is O(n).

The run also shows something useful. Four of the eight answers were 1. Those families had no gene 1, so the count stopped before it began.

## Walk up from the value 1

So ask one question first: which families have gene 1? No two people share a gene, so at most one person holds it. The picture finds that person, then the families it belongs to.

<figure data-figure="line"></figure>

Only the people on that line can have an answer above 1. Everyone else is finished.

The line has a second gift. Each family on it contains the whole family one step below. So we never start again: **walk up from the gene 1, keep every gene collected so far, and add only what is new**. New means the person's own gene, and everything in their other branches.

The first missing number carries over too. A family only gains genes on the way up. So a number that was present stays present, and the count goes on from where it stopped.

Watch the pointer in the picture below. It waits at 2 for two steps. Then gene 2 joins, and it runs past 3, 4 and 5, which were already there.

<figure data-figure="climb"></figure>

The code collects a branch with a stack, a pile of people still to visit. This is a depth-first search (DFS) written as a loop. A recursive one could go 100,000 calls deep on a chain and crash.

### Why it's correct

When we stand on a person, we have collected everyone below them. The branch we came from was collected at earlier steps, and the other branches join now. So the set holds exactly this family, and the count finds its first gap.

If nobody holds gene 1, there is no line, and every answer is 1.

### The mistake to avoid

It is tempting to add only the genes on the line. The branches beside it belong to the families too. The picture below shows what goes wrong without them.

<figure data-figure="line-only"></figure>

The test `other-branch-trap` catches this with three people. The root holds 3, and its two children hold 1 and 2. The right answer for the root is 4, but this version says 2.

### Cost

Each person joins the set once, so all the collecting takes O(n) time. The count only moves up, and it can't pass n + 1, so all the counting together is O(n) as well. The lists of children, the set and the stack take O(n) space.
