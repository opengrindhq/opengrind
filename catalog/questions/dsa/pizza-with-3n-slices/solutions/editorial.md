## Play every game

You choose one slice each round, but your friends' slices disappear too. What you take now changes what you can take later.

The plain way is to play every game. Try each slice as the first pick, remove the two beside it, and play every game on the slices left. Keep the largest total.

The picture below does this on the first example. Six slices make two rounds. The grid has a row for each first pick and a column for each second pick. Watch which cells get a cross.

<figure data-figure="every-game"></figure>

This is correct, because no game is missed. But there are `3n` choices in the first round, `3n - 3` in the next, and so on. They multiply to `3^n × n!` games. Ten rounds already make over 200 billion. The space is O(n²), for the slices left at each round.

## Two rows, one total for each number of picks

Look at the crosses in the grid. The two slices you end up with never touch on the pizza. When you take a slice, the nearest slice on each side goes to a friend.

The grid shows the other direction too: every pair that doesn't touch can be yours. Does that still hold with more rounds? The next picture takes three slices that don't touch, one round at a time.

<figure data-figure="any-set"></figure>

A good order always exists. There are twice as many other slices as wanted ones, so some wanted slice has two or more others on one side. Take that one. Each friend takes one slice, so at least one stays between the wanted slices on either side of it. They still don't touch, and the same argument works for the next round.

So the rounds don't matter. The question is now: choose `n` slices that don't touch, with the largest total.

### Cut the circle

The first and last slices touch, so you leave out at least one of them. Leave out the last, and the rest is a plain row. Leave out the first, and the same holds. Solve both rows and keep the larger total.

### Fill one row

Go along the row. For each slice, keep the best total so far for each number of picks. There are two choices:

- **Skip it.** The total stays what it was one slice back.
- **Take it.** The slice before must be skipped. So add this size to the total two slices back, with one pick fewer.

Keep the larger. Building answers from smaller saved answers like this is called dynamic programming. The picture below fills both rows for the first example. Watch the blue total: it is always two slices back.

<figure data-figure="two-rows"></figure>

### Why nothing is missed

Every allowed choice leaves out the first slice or the last, so it fits in one of the two rows. Inside a row, the best choice either takes the current slice or skips it, and both are compared. No row holds both ends, so every total found is allowed on the pizza.

### The traps

**Taking the largest slice each time.** On `[5, 6, 6, 1, 1, 3]` that takes the first 6 and gives the 5 and the other 6 away. It ends with 9. Taking the 5 and the second 6 gives 11.

**Solving the circle as one row.** On `[9, 1, 1, 1, 1, 9]` that takes both 9s for 18. They touch, so the answer is 10.

**Not counting the picks.** On `[9, 9, 9, 9, 9, 9]` three slices don't touch, for 27. There are only two rounds, so the answer is 18.

### The cost

Each row has `3n - 1` slices and `n` pick counts, and each total takes constant work. That is O(n²) time. The table keeps every total, so the space is O(n²) too. Only the last two lines of the table are ever read, so it could be cut to O(n).
