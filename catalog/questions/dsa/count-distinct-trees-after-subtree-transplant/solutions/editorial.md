## Build every tree and compare it with the ones kept

Listing the picks is easy: every leaf of tree 1 with every node of tree 2. The hard part is telling when two results are the same shape. Their children may come in a different order at every node.

The direct way builds every result. It keeps a tree only when no kept tree has its shape.

Two trees have the same shape when their children can be paired up, each pair with the same shape. So take the children of one tree in turn. For each, look for a child of the other tree that is still free and has the same shape. If one child finds no partner, the shapes differ.

Any equal child will do as the partner. Equal children are interchangeable, so a pairing never has to be undone.

The picture below checks the four results of the first example. Watch the third tree: it matches the first with its two sides swapped.

<figure data-figure="compare-all"></figure>

This is correct, but it is slow. One large test has 29 leaves and 60 branches. That is 1,740 trees, with 420 shapes among them, and a new tree may be checked against every kept one. Write n1 and n2 for the two sizes. There are up to n1 × n2 results, and comparing two trees can cost (n1 + n2)² steps. The worst case is O((n1 × n2 × (n1 + n2))²) time, and keeping every tree takes O(n1 × n2 × (n1 + n2)) space.

The waste is in the comparing. The same small pieces are matched against each other again and again.

## Number every shape, then count the root numbers

Suppose every piece already had a number, with equal numbers for equal shapes. Then matching the children of two nodes would only mean matching two lists of numbers.

So give out numbers from the bottom up. For each node, take its children's numbers and sort them. Look that list up in a dictionary, also called a hash map:

- **The list is new.** The node takes the next free number.
- **The list was seen before.** The node takes the old number, because its shape is an old one.

A leaf has the empty list, so all leaves share one number. The sorting is what makes child order disappear.

The picture below numbers both results of a small test, where tree 2 is the single node U. Watch the two roots: their children's numbers come in opposite orders, but the sorted lists match.

<figure data-figure="numbering"></figure>

Now each pick needs only one number, its root's. Number the branch first. Then number tree 1 from the bottom up, where the chosen leaf has that branch as its one child. Put the root's number in a set. The size of the set is the answer.

The picture below does this for the four picks of the first example.

<figure data-figure="count-numbers"></figure>

### Why equal numbers mean equal shapes

Work up from the leaves, which all have one shape and one number. Higher up, two nodes get the same number only when their sorted lists are equal. So their children pair up with equal numbers, and those pairs already have equal shapes. The other way round, equal shapes give equal lists at every level, so they always get the same number.

### The usual mistakes

Without the sort, mirror images get different lists. On `first_parent = [-1, 0, 0]` and `second_parent = [-1]`, that code returns 2. The answer is 1.

The dictionary must be shared by all picks. If each pick starts with an empty one, the same number can stand for different shapes.

### Cost

Each pick numbers at most n1 + n2 nodes, and sorting the lists adds a log factor. With up to n1 × n2 picks, the time is O(n1 × n2 × (n1 + n2) × log n), where n is the larger size. The dictionary holds the lists, at most O(n1 × n2 × (n1 + n2)) space.
