## Try every move on the first X

Each X must go under some move, but a move can sit in several places. The fewest moves depends on where we put each one.

Start with one thing we know. Some move must cover the first X, and at most three moves can: they start two cells before it, one cell before it, or on it. The order of moves doesn't matter, so we can always make that one next.

So try each of those moves. Every one leaves a string with fewer Xs, and we solve that string the same way. The best choice is the one whose string needs the fewest moves after it.

The picture below runs this on `OXXXO`. Each line of the tree is one move, named by the cell where it starts. Watch how `OOOXO` is solved first, then the other move on `OXXXO`.

<figure data-figure="every-cover"></figure>

It is correct, because every useful move is tried. But each X can branch three ways, and each of those strings branches again. The time grows exponentially, within O(n × 2ⁿ). The calls waiting for an answer each hold a string, so the space is O(n²). A string of 1,000 letters would never finish.

## Cover each leftmost X

Look at the three places again. Every cell before the first X is O already, so covering one of those gains nothing.

The picture below places the move one cell early, on the X, and one cell late.

<figure data-figure="three-starts"></figure>

So the move that starts on the first X is always a best choice. It covers that X, and it reaches as far right as any move that does. We don't need to try the others.

That turns the tree into one walk. Read the cells from the left. On an O, step one cell. On an X, count a move and jump three cells, because that move has dealt with them. Taking the best-looking choice at each step, and never going back, is called a greedy algorithm.

The picture below walks the first example. Watch cell 3: it holds an X, but the first move covers it, so the walk never stops there.

<figure data-figure="walk"></figure>

The last X is at cell 7, the end of the string. A move can't start there, because it must stay inside. It slides left and covers cells 5 to 7 instead. The count is the same, so the code doesn't need a special case. Every string has at least three cells, so there is always room to slide.

### Why it is the fewest

Take any way of clearing the string with the fewest moves. One of its moves covers the first X. Swap that move for ours. Ours covers every cell from the X onward that the old one did, so nothing is uncovered. The count hasn't changed.

The same swap works at the next X, and the next. So our walk uses no more moves than the best way.

### The trap

It is tempting to count the Xs and divide by three, rounding up. On `XOOX` that gives 1. But the two Xs are four cells from end to end, and a move covers three. The answer is 2. Where the Xs sit matters, not only how many there are.

### Cost

The walk only goes forward, and each step does constant work. That is O(n) time. It keeps a position and a count, so it is O(1) space.
