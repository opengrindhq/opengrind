## Search over swaps

Any two positions can be swapped, so there are many first moves. It isn't clear which one is best.

The simplest way is to try them all. Start from the string and make every string one swap away. Then make every string two swaps away, and so on. The first balanced string we take is the answer, because we finish all strings with fewer swaps before it. This is breadth-first search.

The picture below runs it on `]][[`. Watch the two balanced strings, `[][]` and `[[]]`. The search takes the nearer one first.

<figure data-figure="search"></figure>

### Cost

A string of `n` brackets has `C(n, n/2)` arrangements. That is 184,756 for only 20 brackets. Each one has about `n²/4` useful swaps, and each swap builds a new string of length `n`. So the time is O(C(n, n/2) · n³), and storing the strings takes O(C(n, n/2) · n) space. A million brackets are far out of reach.

## Count the unmatched closers

We only want the number of swaps, not the final string. So ask what is wrong with the string.

A closing bracket needs an opening one before it. Read from left to right and keep `depth`, the number of opening brackets still waiting for a partner. A closing bracket pairs with one of them if it can. If `depth` is 0, it has no partner, so add one to `unmatched`.

The picture below reads `]][]][[[`, the fourth example. Watch for the red brackets, which arrive when nothing is waiting.

<figure data-figure="scan"></figure>

Three closing brackets are red. There are as many opening brackets as closing ones, so three opening brackets have no partner either. They all come after the red ones. If one came earlier, a red bracket would have paired with it.

So swap the first red bracket with the last lonely opening one. The next picture shows what that does.

<figure data-figure="swaps"></figure>

The first swap fixes two red brackets. One gets the opening bracket that moved to the front. The other moved to the back, where an opening bracket waits before it. When only one red bracket is left, it takes a whole swap.

So the answer is half of `unmatched`, rounded up: `(unmatched + 1) // 2`. The scan is greedy: it pairs each closing bracket as soon as it can.

### Why fewer swaps can't work

Take the string from its start up to the last red bracket. It has `unmatched` more closing brackets than opening ones. In a balanced string, no start has more closing than opening.

One swap can take one closing bracket out of that part and bring one opening bracket in. That lowers the extra by two at most. So we need at least half of `unmatched`, rounded up, and the swaps above reach that number.

### The traps

**One swap for each red bracket.** On `]][[` that gives 2, but swapping the first and last brackets is enough.

**Rounding down.** On `][` there is one red bracket. Half of 1 rounds down to 0, but the string needs 1 swap.

**Letting `depth` go below zero.** On `][][][` only the first bracket is red. With `depth` at -1, the next closing bracket looks red too, although it has a partner. That counts 3 and returns 2, but the answer is 1.

### Cost

Each bracket is read once, with constant work, so this is O(n) time. We store two counts, so it is O(1) space.
