## Count walks recursively

A route can wander. It may turn back, drive through the finish and come home to it later. So there is no neat list of routes to count, and there can be a huge number of them.

What we can always say is what a route does next. From the current city it can stop, which counts if this is the finish. Or it can move to any other city it has the fuel for. So try them all, and do the same again from the new city with the fuel that is left.

The picture below uses cities at positions 1, 2 and 3. We start in city 0 with 3 fuel, and city 1 is the finish. Each box is one route, and the lines down to it are its moves. Watch the first green box: its route has reached the finish, and longer routes still grow from it.

<figure data-figure="every-route"></figure>

Four boxes are green, so there are 4 routes. Every move that fits is tried, so none is missed. Every move burns at least 1 fuel, so the recursion always ends.

The trouble is the pair of orange boxes. Two different routes stand in city 2 with 1 fuel left, and the same work follows each. Here it costs little: 8 boxes for 5 different pairs of city and fuel. With 200 fuel it is almost all the work.

Each city has up to `n - 1` moves, and a route has at most `fuel` of them. That is O(n^fuel) time. The call stack takes O(fuel) space.

## Fill a table by fuel left

What can happen next depends only on the city we are in and the fuel left. How we got there makes no difference. So there are only `(fuel + 1) × n` different questions, and each needs answering once.

Give each question a cell. `ways[f][c]` is the number of ways to finish from city `c` with `f` fuel left:

- 1 if `c` is the finish, for stopping here.
- Plus `ways[f - d][j]` for every other city `j` at a distance `d` of at most `f`.

Two cities never share a position, so every move burns at least 1 fuel. That means a cell only reads rows with less fuel. Fill the rows from 0 fuel upward, and whatever a cell reads is already final.

The picture below fills the table for the same trip. The purple cell is being filled, and the blue cells are the ones it adds. City 2 with 1 fuel left, the question asked twice before, is now one cell.

<figure data-figure="fuel-rows"></figure>

The answer is the cell for the start city with all the fuel, `ways[fuel][start]`. Building up answers to small questions this way is called dynamic programming.

### Why it's correct

A route's first choice is to stop or to move to one particular city. Those choices never overlap, and together they cover every route. So adding them counts each route exactly once.

The trap is to stop at the finish for good, giving its cells a fixed 1. On the trip above, that returns 2 instead of 4. It loses the two routes that go through city 1, leave it and come back.

The counts grow fast, so keep each cell modulo `10^9 + 7` as you store it. Waiting until the end overflows a 64-bit number in Java and C++.

### Cost

There are `(fuel + 1) × n` cells, and each looks at `n` cities. That is O(fuel × n²) time, about 2 million steps at the limits. The table takes O(fuel × n) space.
