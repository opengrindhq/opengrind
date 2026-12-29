## Try both choices at every plot

Two sides, `n` plots each, and every plot can matter to the next. Counting whole streets at once is hard to keep straight.

So look at what the rule connects. It only speaks of neighbors on the same side. Nothing on the north side ever blocks the south side. The picture below lists every way to fill each side of the first example, and pairs them up.

<figure data-figure="both-sides"></figure>

Any north side fits any south side, so the two counts multiply. Both sides have the same `n` plots, so they have the same count. We count one side and multiply that number by itself.

Now one side. Look at its last plot, which is either empty or has a house. The next picture sorts the ways by that choice.

<figure data-figure="last-plot"></figure>

- **Empty:** the `n - 1` plots before it can be filled in any allowed way.
- **A house:** the plot before it must stay empty. The `n - 2` plots before that can be filled in any allowed way.

Every way is in exactly one of the two groups, so the counts add. A function can call itself for both groups and add what comes back. With no plots left there is one way, which is to do nothing more.

Step through the tree below. Each line is one choice for a plot, and each grey circle is one finished side. Watch the two orange boxes: they ask the same question, and both are worked out.

<figure data-figure="choices"></figure>

The answer is right, but the tree has a separate end for every way to fill the side. At 100 plots that is more than 900 billion billion ends.

Each call makes two more, and the tree is up to `n` levels deep. That is O(2^n) time. The calls waiting on each other take O(n) space.

## Count one side with a loop

The number of ways to fill 3 plots is the same every time we ask. So count each length once, starting from the shortest.

Each new count needs only the two before it. We keep `cur`, the count for the plots so far, and `prev`, the count for one plot fewer. Their sum is the next count. Then both move up by one plot.

The picture below fills one side of the second example this way. The top part shows the two choices for the newest plot. The bottom row shows the count each choice brings, in the same color.

<figure data-figure="two-counts"></figure>

Building each answer from smaller answers already worked out is called dynamic programming. The counts 1, 2, 3, 5, 8, 13 are Fibonacci numbers.

### Why it's correct

Before each pass, `cur` and `prev` are the true counts for the two shorter sides. The new plot is empty or has a house, never both, so their sum misses nothing and repeats nothing. The start is true as well. No plots is one way, and one plot is two ways: empty or a house.

At the end, `cur * cur` counts every pair of a north side and a south side.

The remainder needs care. The loop reduces each sum, which doesn't change the final remainder. But the last multiplication can go past `10^9 + 7` again, so it must be reduced too. At `n = 22` one side has only 46,368 ways, yet its square is over two billion. Leaving out that last step fails there.

That product also needs a wide enough type. Two counts just under `10^9 + 7` multiply to about `10^18`. That fits in a 64-bit integer, but not in a 32-bit one. It is also more than a plain JavaScript number holds exactly, so that version uses `BigInt`.

### Cost

The loop does one addition for each plot from 2 to `n`, so it takes O(n) time. It keeps two counts however long the street is, so it uses O(1) space.
