## Combine the two smallest

A common symbol should get a short code. But a short code uses up space: once `0` is taken, every other code must start with `1`. So how short should each one be?

### Codes as a tree

Draw the codes as a tree. A line to the left is a `0`, a line to the right is a `1`, and a symbol's code is the path from the top down to it. No code may start another, so nothing hangs under a symbol. Every symbol is a leaf.

The picture below shows two such trees for the first example. The first gives every symbol the same length. The second gives the 45 a short code.

<figure data-figure="code-paths"></figure>

A symbol pays its frequency once for every line above it. So the question becomes: which tree puts the rare symbols deep and the common ones high, at the smallest total?

### Which symbols go deepest

In a best tree, the deepest symbols come in pairs. A symbol hanging alone could move up a line and save bits.

The picture below takes the second tree and trades its deepest pair for the two rarest symbols.

<figure data-figure="swap"></figure>

This works on any tree. The rare symbols move down, the more common ones move up, and the total stays the same or falls. So some best tree has the two rarest symbols as a pair at the bottom.

Now join that pair into one piece, weighing as much as both together. The pair stays together from here on, so the piece acts like a single symbol. That leaves the same question with one symbol fewer, and we do it again.

### Build it from the bottom up

Each round needs the two lightest pieces, then puts one new piece back. A **min-heap**, also called a priority queue, does both cheaply. Its lightest item is always in front.

1. Put every symbol in the heap, weighted by its frequency.
2. Take out the two lightest pieces and join them under a new node.
3. Put the new node back, weighted by their sum.
4. Repeat until one piece is left. It is the whole tree.

In the picture below, watch the third join. The 14 made by the first join is lightest again, so it is joined a second time.

<figure data-figure="join-lightest"></figure>

This method is called Huffman coding.

### Read the codes

Walk the finished tree from the top, carrying the path. The picture below visits every circle once and writes a code at each symbol.

<figure data-figure="read-codes"></figure>

Ties can be joined in any order, and left and right can be swapped. The codes change, but the total doesn't.

### Where it goes wrong

- **Giving every code the same length.** On `freqs = [1, 1, 1, 100]` that takes 206 bits, but 108 is possible.
- **Joining the two heaviest.** On `freqs = [1, 2, 3]` that takes 11 bits, but 9 is possible. The heavy symbols end up deepest.
- **Not putting the joined piece back in its place.** Sort `[4, 4, 4, 4]`, join from left to right onto one growing piece, and you pay 36 bits. The best is 32.
- **Weights that overflow.** 100,000 symbols of 10^9 each add up to 10^14, so weights need 64 bits.

### Cost

There are `n - 1` joins. Each takes two pieces out of the heap and puts one back, at O(log n) each. That is O(n log n) time. The walk visits fewer than `2n` nodes, and writing the codes takes as long as the codes are.

The heap and the tree take O(n) space, besides the text of the codes themselves.
