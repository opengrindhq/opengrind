## Compare each node with every later node

The list is not sorted, so two equal values can sit at opposite ends. A node alone can't tell you whether it is a repeat, a node whose value is already in an earlier one.

The plain way takes each node in turn as `cur`. It walks every node after it, and removes the ones that hold the same value. To remove a node, link the node before it to the node after it.

The picture below runs this on the first example. Watch the brace: it covers the nodes compared with `cur`.

<figure data-figure="compare-all"></figure>

It is correct. If a node had a repeat ahead, that repeat is gone before `cur` gets there. So every node `cur` reaches is the first with its value.

It is also slow, because the end of the list is read again for each `cur`. With 10,000 different values, that is about 50 million comparisons. The time is O(n²) for `n` nodes, and the extra space is O(1).

## Walk once and remember the kept values

One walk would be enough if each node could be judged on the spot. The tempting shortcut is to compare each node with only the next one. The picture below tries it.

<figure data-figure="neighbours"></figure>

That works on a sorted list, where equal values sit side by side. Here it removes nothing at all.

### What to remember

A node is a repeat when its value is in any earlier node. So remember every value kept so far, in a hash set called `seen`. A hash set can say whether it holds a value without reading through the others. One lookup now replaces a walk over the list.

At each node there are two cases:

- **Its value is not in `seen`:** the node stays. Add its value, and move `prev` onto the node.
- **Its value is in `seen`:** the node is a repeat. Link `prev` past it, and leave `prev` where it is.

The picture below walks the same list. Watch `prev`: it is always the last node kept.

<figure data-figure="walk"></figure>

The first node needs no special case. `seen` is empty when we check it, so it always stays. That gives `prev` a node before the first removal, and it means `head` is still the right thing to return.

### Why it never misses

Every value met so far is in `seen`, because the first node with it was kept and added. So the lookup finds every repeat, however far back the first node is. And a value gets into `seen` only from an earlier node, so no first node is removed by mistake.

### Two slips

Moving `prev` after a removal breaks the second example, `4, 4, 4, 4`. `prev` then stands on a removed node, and the next link is written there. The result is `4, 4`, not `4`.

Counting every value first, then removing each value with a count above one, loses the first node too. On `9, 9` it returns an empty list, but the answer is `9`.

### Cost

Each node is checked once, with one lookup that takes O(1) time on average. The total is O(n) time. `seen` holds up to one value per node, so the extra space is O(n). That memory is the price of the speed: the plain way needs none.
