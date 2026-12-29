## Try every order of captures

Ada wants a long trip now, but each trip also moves the knight. The cell where it lands sets the price of every trip after it. So the longest trip can be a bad pick.

First we need the price of a trip: the fewest knight moves between two cells. Distance on the board is no guide, because a cell right beside the knight can be three moves away. So we search outward from the knight, one round for each move. This is a breadth-first search. The picture below runs it from the start of the last example.

<figure data-figure="rounds"></figure>

One search from the start and one from each pawn give the price of every trip. After that, the board no longer matters.

Now the game. After a pick, what counts is the trip plus everything still to come. On her turn, Ada takes the pawn with the largest such total. On his, Ben takes the smallest. The picture below scores the whole game this way, last captures first.

<figure data-figure="every-order"></figure>

C is the longest first trip, at 4 moves, but it ends in 9. Opening with B takes 3 moves and ends in 10.

This is correct, because every order is tried and each player answers as well as they can. But 15 pawns have about 1.3 trillion orders. The time is O(n × n!). The recursion is `n` deep, and each level keeps its own list of the pawns left, so the space is O(n²). The trips fit in that too.

## Table over pawn sets and knight cells

Many of those orders ask the same question again. The picture below shows two orders of a four-pawn game that meet.

<figure data-figure="same-rest"></figure>

The rest of the game depends only on which pawns are left and where the knight stands. Whose turn it is follows from the first: count the pawns gone, and an even count means Ada. So we keep one entry for each pair, and never work it out twice.

A set of pawns fits in one number, a bitmask, where bit `j` is 1 while that pawn is left. Taking a pawn clears a bit, so the number gets smaller. If we go through the numbers from 0 upward, every entry we need is already filled. This is dynamic programming over sets, and taking turns between the largest and the smallest is called minimax.

In the picture below, watch one row at a time. Each new entry adds a trip to an entry from a row above. Ben's rows keep the smaller total, and Ada's last row keeps the largest.

<figure data-figure="pawn-sets"></figure>

### Why it's correct

With no pawns left, nothing is still to come, so the first row is 0. Every other entry tries each pawn the player can take, and adds the trip to the exact score of what follows. Then it keeps the total that player would pick. So it is exact too, and so is the last one.

Two slips give a wrong total. If Ben also takes the largest, `trap-spread` gives 17 instead of 14. If every trip is measured from the start instead of the knight's current cell, the last example gives 8 instead of 10.

### Cost

There are 2ⁿ sets and `n + 1` cells, and each entry tries at most `n` pawns. That is O(2ⁿ × n²) time and O(2ⁿ × n) space. For 15 pawns the table has about half a million entries. The searches add `n + 1` passes over the 2,500 cells, which is small beside it.
