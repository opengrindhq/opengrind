## Replay the crashes

A crash changes the road. The cars in it stop, and a stopped car can be hit by the next one. So one crash can lead to many more.

The direct way is to replay them. Only neighbours can crash, and only three pairs do. `RL` is head-on and adds 2. `RS` and `SL` are a moving car running into a stopped one, and add 1.

Read the road from left to right. When two neighbours crash, add their collisions and turn both into `S`. Repeat until a pass finds nothing.

The picture below replays the fourth example. Watch car 4. In the first pass the car ahead of it is still moving, so it has nothing to hit. It crashes only in the second pass.

<figure data-figure="replay"></figure>

This gives the right total, but it can need many passes. Take 50,000 cars moving right, then 50,000 moving left. Each pass stops only one more of the cars moving right, so there are about 50,000 passes over 100,000 cars. That is O(n²) time. The copy of the road takes O(n) space.

## Trim the edges and count the moving cars in the middle

The replay works out who hits whom, and when. The question asks only for the total, so look at what one car adds.

A car that crashes stops for good, so each moving car crashes at most once. A head-on crash adds 2 for its two moving cars. Running into a stopped car adds 1 for its one moving car. Either way, **each moving car that crashes adds 1**. A stopped car adds nothing of its own.

So the total is the number of moving cars that ever crash. It is easier to find the ones that never do.

Cars at the left end that move left have nothing in front of them. The same goes for cars at the right end that move right. Drop both groups.

Every other moving car must crash. Say it moves right. The last car we kept doesn't move right, or we would have dropped it. So somewhere ahead there is a car that is stopped or coming closer. Our car can't get past it. The same holds the other way round for a car moving left.

The picture below runs this on the same eight cars. First it crosses out the ends. Then watch the brace: it covers the cars ahead of the current one, and one of them always blocks it.

<figure data-figure="middle"></figure>

The answer is the number of green cars, 4. The replay found the same total.

### The trap at the ends

Both ends need the trim. On `SRRR` nothing ever crashes, but trimming only the left end counts three cars. On `LLRR` every car drives away, so counting every moving car gives 4 where the answer is 0.

A stopped car also ends the trim. In `LSLR`, car 2 moves left but isn't at the end: the stopped car 1 is in its way. So stop at the first car that doesn't fit, and don't drop every `L`.

### Cost

The trims and the count together look at each car at most twice, so this is O(n) time. We keep two positions and one count, which is O(1) space.
