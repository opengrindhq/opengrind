## Give each route its own visited set

At each cell the walk must choose a way on, and the gold beside it is a poor guide. The richest neighbour may be a dead end. A poorer one may lead to a long walk.

The start is no easier to choose. In the three-cell grid below, the richest cell is in the middle of the best walk, so starting there loses part of it.

The limits help us here. At most 25 cells hold gold, and no walk uses a cell twice. So we can try every walk from every start.

From a cell, try each neighbour that holds gold and isn't on this walk yet. Follow it as far as it goes. The most gold from a cell is its own gold plus the best of its ways on.

Each walk must know which cells it has used. The simplest way is to give it a set of its own. Every step copies the set and adds the new cell, so two walks never disturb each other.

In the picture below, each step adds one more start. Each box is a cell the search entered.

<figure data-figure="every-walk"></figure>

This is correct, but every step copies a whole set. With `g` gold cells, that is up to `g` cells copied each time. The space is O(g²), because every cell on the current walk holds its own set.

## Mark a cell on the way in, unmark it on the way out

The search follows one walk at a time. So all the walks can share one grid of marks, as long as the marks show only the cells of the current walk.

That gives two small rules. Mark a cell when the walk steps onto it. Unmark it once all its ways on have been tried, just before stepping back.

Following one way to its end before trying the next is called depth-first search. Undoing a choice on the way back is called backtracking.

The picture below steps through the same grid. Watch the 5: all three starts pass through it, and each finds it free.

<figure data-figure="mark-and-free"></figure>

### Why the marks must come off

A mark means "on this walk now", not "seen before". The picture below leaves out the line that unmarks, on the test `greedy-trap`. A walk steps back from the 8, the 7, the 6 and the 5, and all four stay marked. The best walk needs them in another order, so it is never tried.

<figure data-figure="never-freed"></figure>

### Why nothing is missed

Every walk begins at some gold cell, and we start from all of them. At each cell we try every step the rules allow. A step is refused only when it leaves the grid, finds no gold, or lands on this walk's own cells. So every walk is tried, and the best one is among them.

Following the richest neighbour doesn't do that. On `greedy-trap` it collects 34 at most, and the answer is 45.

### Cost

After the first step, a cell has at most three ways on, because the walk came in through the fourth side. With `g` gold cells that gives O(g × 3^g) time in the worst case, plus O(m × n) to scan the grid.

Real walks soon run into the edge or into themselves. On a 5 × 5 grid full of gold, the search enters a cell about 3 million times. That is far below the bound.

The marks take O(m × n) space. The recursion is at most `g` calls deep, which fits inside that.
