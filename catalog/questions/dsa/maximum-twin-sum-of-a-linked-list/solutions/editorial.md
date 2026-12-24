## Walk to each twin

The rule for twins is simple: node `i` goes with node `n - 1 - i`. The hard part is getting to them. A node in a linked list knows only the next node, so there is no way to jump to the end or to step back.

The simplest way is to walk. Count the nodes once. Then, for each pair, walk from the head to node `i`, and walk from the head again to its twin. Add the two values and keep the largest sum.

The picture below runs this on the fourth example. Watch the grey boxes: they are walked again for every pair.

<figure data-figure="walk"></figure>

It is correct, because every pair is added. But the two walks for a pair follow `n - 1` links together. With 100,000 nodes there are 50,000 pairs, so that is about 5 billion links. This is O(n²) time and O(1) space.

## Copy the values into an array

An array can be read at any index at once. So walk the list one time and copy its values into `values`. The twin of index `i` is index `n - 1 - i`, one read away.

The picture below shows `i` moving in from the front while `j` moves in from the back.

<figure data-figure="copy"></figure>

Each node is copied once and each pair is added once, so this is O(n) time. The copy holds all n values, which is O(n) extra space.

What did the copy give us? Only a way to read the second half from its last node back to the middle. The list can do that without a copy.

## Reverse the second half

Every pair has one node in the first half and one in the second. As `i` moves forward through the first half, its twin moves backward through the second. If the links of the second half pointed the other way, both moves would be one link.

That takes three short walks.

**1. Find the second half.** `slow` follows one link a pass and `fast` follows two. When `fast` runs off the end, `slow` has gone half as far. This is called fast and slow pointers.

<figure data-figure="middle"></figure>

**2. Turn it round.** From `slow` to the end, point each node at the one before it. Turning a link loses the way forward, so the code saves the next node first.

<figure data-figure="turn"></figure>

**3. Walk both halves together.** `first` starts at the head, and `second` at the old last node, where `prev` stopped. Each column of the picture below is a pair of twins.

<figure data-figure="pairs"></figure>

### Why it is correct

`first` and `second` start on twins, the first node and the last. Each pass moves `first` one node in from the front and `second` one node in from the back, so they are always twins. The list has an even length, so the turned half has exactly n / 2 nodes, one for each pair. No pair is missed or added twice.

The loop must stop when `second` runs out, not `first`. The last node of the first half still links to the node after it, so `first` has one more node to go to.

### Three traps

- **Starting the second half one node late.** The two middle nodes are twins too. On the test `two-nodes`, 5 and 9, this leaves no pair at all and returns 0. The answer is 14.
- **Pairing the halves without turning the second one.** On the first example, 7, 3, 6, 2, it adds 7 + 6 and returns 13. The answer is 9.
- **Adding the two largest values.** They may not be twins. On `largest-values-trap`, 10, 1, 1, 9, 8, 1, it returns 19, but the answer is 11.

### Cost

Finding the middle, turning the links and adding the pairs take n / 2 passes each. That is O(n) time. Only a few pointers are kept, so it is O(1) extra space.

The list is left with its second half turned. If the caller still needs it, turn that half round once more before returning.
