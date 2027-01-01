## Follow every chain

One inequality is always easy to meet. Trouble comes from several together: `a < b`, `b < 3` and `a > 3` each look fine, but they can't all be true.

To see why, chain them. Write every inequality in one shape, `y < x + gap`, and draw it as an arrow from `x` to `y`. `a < b` is an arrow from `b` to `a` with gap 0. For a constant, add a box for the number zero. `b < 3` is then an arrow from 0 to `b` with gap 3, and `a > 3` turns round to say `0 < a - 3`.

Following arrows adds up their gaps. The picture below starts at `b`. Watch what the chain says when it comes back.

<figure data-figure="round-a-loop"></figure>

**Inequalities clash only when a loop says that something is below itself.** That happens in two cases. The gaps add up to less than 0. Or they add up to exactly 0 and at least one sign is strict. So `a <= b`, `b <= c`, `c <= a` is fine: make all three equal.

This method tries every chain from every box. It is correct, but the number of chains explodes. With V boxes and E arrows, the time can reach O(E^V). The space is O(V + E). We need to find a bad loop without walking each one.

## Difference constraints with Bellman-Ford

### One number per arrow

There are two kinds of bad loop, so first make them one. Multiply each gap by 30, and take 1 off when the sign is strict. Call the result the arrow's cost.

<figure data-figure="costs"></figure>

**Now a loop is bad exactly when its costs add up to less than 0.** There are 27 boxes, so a loop that visits no box twice has at most 27 arrows and loses at most 27. If its gaps add up to 1 or more, it gains at least 30 and stays above 0. If they add up to 0, a single strict sign takes it below.

### Lower totals until they settle

Give every box a total, starting at 0. An arrow from `u` to `v` with cost `w` allows `v` at most `total[u] + w`. If `v` holds more, lower it. Going through all the arrows once is a pass.

The picture below runs passes on the first example. Watch `a`: it is lowered twice, because `b` fell after `a` was worked out.

<figure data-figure="settle"></figure>

### Why it's correct

If a pass changes nothing, every arrow holds, and the totals give the values. Here `a`, `b`, `c` and 0 end at -2, -1, 0 and -33. Measured from -33, the letters stand at 31, 32 and 33. Divided by 30, they are a little over 1 and still in order, so all four inequalities are true.

If there is a bad loop, the totals never settle. Were all its arrows to hold, going once round would put a total below itself.

With no bad loop, each total is the cheapest path into its box, from any box. Such a path needs no box twice, so it has at most 26 arrows, and each pass gets at least one more of them right. So 26 passes finish the work and the next changes nothing. The code allows 28. If the last one still lowers a total, the answer is `false`.

Inequalities of the form "one value minus another is at most a number" are called difference constraints. Finding a negative loop by repeated passes is the Bellman-Ford algorithm.

Two near misses are worth running. Treating `<` as `<=` lets `example-2` through. Treating `n > 7` as `n >= 8`, as if values were integers, fails `fraction-gap`, where 7.5 fits.

### Cost

Each pass looks at E arrows, and the number of passes grows with V, the number of boxes. So the time is O(V · E). The totals and the arrows take O(V + E) space.
