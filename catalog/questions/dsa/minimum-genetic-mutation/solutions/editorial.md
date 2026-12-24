## Search outward one mutation at a time

Several mutations may be allowed from one gene, and nothing on the gene says which one leads to the end soonest.

First, find the mutations that are allowed. A gene has eight places, and each can change to three other letters. That makes 8 × 3 = 24 genes one mutation away. Put the bank in a set, which can tell whether it holds a gene without reading them all. Then look up each of the 24.

The picture below does this for the start gene of the first example, one place a step.

<figure data-figure="changes"></figure>

Now we can move. A tempting walk takes the first bank gene that fits, moves there, and does the same again. The picture below runs that wrong walk.

<figure data-figure="first-fit"></figure>

It takes 5 mutations, and 4 are enough. The walk chose before it had seen the other choices, and it never went back.

So don't choose. Take every gene one mutation from the start, then every gene two mutations away, and so on. The first time the end gene is made, no shorter way can exist, because all the nearer genes were tried.

A queue gives this order. New genes join at the back, and the next gene comes off the front. Each one carries its number of mutations. This is breadth-first search.

The picture below runs it on the fourth example. Watch `TAAAAAAC`: two genes lead to it, but it joins the queue only once.

<figure data-figure="outward"></figure>

### Why the first arrival is the fewest

Genes leave the queue in order of their mutation count. So the first gene to reach another one gives it the smallest count it can have. A later arrival can't improve it, so we skip any gene already seen. Skipping also stops the search from going back and forth between two bank genes forever.

If the queue runs empty, every gene that can be reached was taken and none led to the end. The answer is `-1`.

### Traps

- **The start gene may be missing from the bank.** From `CCCCCCCC` to `CCCCCCCA`, with only `CCCCCCCA` in the bank, the answer is 1. Only the genes you move to need to be there.
- **The end gene must be in the bank.** Look a new gene up before comparing it with the end gene.
- **Equal genes need no mutation.** Return 0 before the search, even when the bank is empty.

### Cost

Let `b` be the number of genes in the bank and `L` the length of a gene. Each gene is taken at most once. It tries 4 letters at each of `L` places, and building and looking up one new gene costs `L` steps. That is O(b × L × 4 × L) time. For the start gene and 10 bank genes, that is at most 11 × 32 = 352 lookups.

The bank set, the seen set and the queue hold each gene at most once, so space is O(b × L).
