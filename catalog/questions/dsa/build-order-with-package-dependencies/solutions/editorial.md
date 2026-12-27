## Build what is ready, repeatedly

The pairs list every package, but we only want the target and what it needs. And what it needs has needs of its own. So there are two jobs: find the packages, then order them.

The slow way does both by searching again and again. Read all the pairs to see what one package needs. Then try the packages in turn, building any that has all it needs, and start over. In a chain of `n` packages, each pass may build only one. With `n` passes over `m` pairs, that is about n × m steps, or 10 billion at the largest size.

We can avoid the repeated reading. Go through the pairs once and store two lists for each package: what it needs, and which packages need it.

### Find what the target needs

Draw each pair `[a, b]` as an arrow from `a` to `b`, the package it needs. Everything the target needs can be reached by following arrows from it.

The picture below walks the fourth example from package 6. Watch package 1: two packages need it, but it joins the list once.

<figure data-figure="collect"></figure>

Packages 3 and 5 are never reached. They need each other, but that is not our problem, because 6 needs neither.

### Build them in order

Now only the needed packages matter. For each one, count the arrows that leave it. That is how many packages it still waits for.

A count of zero means nothing holds the package back, so it is ready. Building it can only change the packages that need it. Each of those waits for one fewer, and one that drops to zero is ready next.

The picture below continues with the same example. Watch package 4: it needs both 2 and 1, so it is ready only after the second one is built.

<figure data-figure="build"></figure>

An order like this is called a topological sort, and building it from counts is Kahn's algorithm.

### Why it works

A package is built only at a count of zero, when all it needs is already in the order. So nothing comes too early.

Suppose some needed packages are never built. Each still waits for another one that was never built. Follow those waits, and with a limited number of packages you must meet one twice. That is a cycle, so no order exists.

### The trap

A cycle doesn't stop everything. In the picture below, packages 2 and 3 need each other, but package 1 is still built.

<figure data-figure="stuck"></figure>

The code holds `[1]` at the end, and returning that is wrong. Compare its length with the number of needed packages. One is fewer than four, so the answer is an empty list.

Compare with the needed packages, not with `n`. In the fourth example, five packages are built out of seven, and that order is complete.

A repeated pair needs no special care. It adds two to the count, and it also puts the package twice in the list of packages to lower. Both come off together.

### Cost

Each package is looked at once and built at most once. Each pair is followed once in the walk and crossed off at most once in the build. With `m` pairs, that is O(n + m) time. The two lists for each package and the counts take O(n + m) space.
