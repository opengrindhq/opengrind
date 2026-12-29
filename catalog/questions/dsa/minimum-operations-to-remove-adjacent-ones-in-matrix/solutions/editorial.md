## Maximum matching on touching pairs

When two 1s touch, one of them must go. Which one? A removal that looks fine here can cost two more next door.

You could try every set of 1s to remove. With `k` ones that is 2ᵏ sets, and a grid can hold 10,000 ones.

A single scan is tempting. Read the grid in order, and keep each 1 unless a kept one is right above it or to its left. The picture below runs that on the last example. Watch what happens after cell 7 is kept.

<figure data-figure="keep-first"></figure>

It removes three cells, but two are enough. When the scan reaches cell 7, it can't know what lies below and to the right. So we stop asking which cells to remove, and count something else.

### Count dominoes instead

Lay a domino over two touching 1s. Lay as many as you can, but never cover a cell twice.

Each domino holds a touching pair, so it needs a removal. Two dominoes share no cell, so one removal can't serve both. So you need at least as many removals as there are dominoes. The picture below shows this, and one more fact we will need.

<figure data-figure="chessboard"></figure>

That number is also enough: the most dominoes you can lay **is** the answer. We prove it below. First, how do we lay the most?

### Swing a domino aside

Every domino covers one dark cell and one light cell. So give each dark cell one turn to get a domino.

If one of its light neighbours is free, lay the domino there. If a light neighbour is covered, don't give up. Its domino belongs to another dark cell, which may have a different light cell to use. Can it move? That is the same question again, so the function `try_cell` calls itself.

The picture below shows all three turns. Watch cell 8: the light cell it wants is taken, and it still gets a domino.

<figure data-figure="lay-dominoes"></figure>

The names people search for: a set of pairs that share no cell is a matching. Here the pairs join two colours, so this is maximum bipartite matching. This way to find one is Kuhn's algorithm.

`seen` holds the light cells asked for in this turn. Without it, cell 4 would ask for cell 7 again, find its own domino there, and never stop. It must start empty on every turn. In the last example, cell 4's turn marks cell 7. Keep that mark, and cell 8 can't even ask.

### Why that many removals are enough

We need one cell from each domino, chosen so that every touching pair loses a cell. The rule is short:

- Remove every light cell that a failed search asked for.
- From each other domino, remove the dark cell.

The picture below applies it to the last example.

<figure data-figure="which-go"></figure>

First, this takes one cell from each domino and nothing else. A light cell that a failed search asked for is always covered, or the search would have succeeded.

Now take any touching pair, dark cell D and light cell L. If a failed search asked for L, then L is gone. If none did, then no failed search reached D either, since D would have asked for L. So D has a domino. The light cell of that domino wasn't asked for, because that would have led to D. So the rule removes D.

Later turns don't spoil this. A search that enters the cells of an earlier failed one finds no free cell there, so none of those dominoes ever move. That is also why one turn for each dark cell is enough.

This equality, the most pairs that share no cell and the fewest cells that touch every pair, is König's theorem. It needs the two colours.

### Cost

Let V be the number of cells and E the number of touching pairs. In one turn each light cell is asked for at most once, so each touching pair is looked at once at most. Only dark cells take a turn, about half of V, so that is O(V × E) time. A cell has at most four neighbours, so E is below 2V.

On a full 100 × 100 grid, 5,000 dark cells take a turn and there are about 20,000 touching pairs. So the bound is about 100 million steps. Most searches end after a few cells, so real runs stay far below it.

`match`, `seen` and the nested calls take O(V) space.
