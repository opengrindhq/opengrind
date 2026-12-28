## Take the smaller end

The answer is the same values in another order. The hard part is noticing how much of that order the list already has.

The simplest way ignores the shape. Copy the values out and sort them. That is correct, but it takes O(n log n) time.

Now use the shape. A list that rises and then falls is called bitonic. The rising side is in order from the head. The falling side is in order when we read it backward from the tail. So why not write one side and then the other? The picture below tries that on the last example.

<figure data-figure="joined-sides"></figure>

The two sides overlap. The tail holds 3, which belongs right after 2, but it is written only after 9. The sides have to be mixed by size.

To mix them, we need the smallest value first. The next picture shows the only two places it can be.

<figure data-figure="lowest-at-an-end"></figure>

**In a list that rises and then falls, the smallest value is always at one of the two ends.** So compare the head and the tail, write the smaller one, and move that end one node inward. What is left still has one peak, so we can do the same again.

The links make both moves cheap. `left` follows a node's next link, and `right` follows its previous link. The code gets the values as an array, so there these moves are `left += 1` and `right -= 1`.

The picture below runs this on the same list. Watch the green spread from the outside in, toward the peak.

<figure data-figure="smaller-end"></figure>

Moving two positions toward each other like this is called two pointers. It is also a merge: two ordered runs, one read from each end, become one.

### Why the order is right

Each step writes the smallest value still waiting. So no later step can write anything smaller, and the result never goes down. Each step also uses up exactly one node, so every value is written once.

Two near-misses to avoid:

- The loop must run while `left <= right`. With `left < right` it stops when they meet, and the peak is never written. On `[5]` that returns an empty list.
- When the two ends are equal, move only one of them. Moving both loses a value: `[0, 1, 0]` would give `[0, 1]`.

### Cost

Each step does one comparison and writes one value. There are `n` steps, so this is O(n) time. The returned list takes O(n) space. Beyond that we keep only the two positions and the two values being compared.
