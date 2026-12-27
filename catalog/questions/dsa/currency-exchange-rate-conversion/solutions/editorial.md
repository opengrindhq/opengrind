## Breadth-first search with running product

The rate you want is often in no quote. In the fourth example, nothing says what currency 0 buys of currency 4. You have to build it from the quotes you do have.

Say one unit of `A` buys 2 of `B`, and one unit of `B` buys 10 of `C`. Then one unit of `A` buys 2 × 10 = 20 of `C`. So a chain of quotes gives a rate, and you multiply once for each quote. The question becomes how to find a chain.

### First try: follow the quotes as written

Draw each currency as a box, and each quote as an arrow that carries its rate. Then walk from the source along the arrows. The picture below does that on the fourth example.

<figure data-figure="one-way"></figure>

The walk gets stuck one arrow short of the target. The quote it needs is there, but it was written from the target's side. The test `reverse-trap` breaks this idea too.

### Use every quote both ways

If one unit of 4 buys 0.4 of 3, then one unit of 3 buys 1 ÷ 0.4 = 2.5 of 4. So each quote gives a second arrow, going back, with one divided by its rate.

<figure data-figure="both-ways"></figure>

### One chain is enough

There can be many chains between two currencies. With two ways round at each of 30 places, there are about a billion, so we can't try them all.

We don't have to. The quotes agree, so every chain to a currency brings the same amount. The first one to arrive settles it, and each currency needs its amount worked out once.

Start with 1 unit of the source. Take the currency that has waited longest, and multiply its amount along each of its arrows. A currency with no amount yet gets one and joins the line. A currency that has one is skipped. In the picture below, watch currency 3 when a second chain reaches it.

<figure data-figure="carry"></figure>

This is a breadth-first search: a walk that takes currencies in the order they were found. A depth-first search, which follows one chain as far as it goes first, gives the same answer.

### When there is no chain

In the third example the only quote joins 0 and 1, and the target is 2. The walk takes 0, then 1, and has nothing left to take. The picture below shows where it ends.

<figure data-figure="no-chain"></figure>

A target with quotes of its own can be out of reach too, when those quotes only lead to each other. That is the test `no-path`.

### Why it's correct

Each amount is the true rate from the source, because each step multiplies a true amount by a true rate. Every currency that joins the line is taken in turn, and all its arrows are followed. So the walk reaches everything a chain can reach. If the line runs empty first, no chain exists and the answer is -1.

A source equal to the target needs no special case. It is taken first, with the amount 1.

The skip also makes the walk end. Every quote has an arrow back, so without it two linked currencies would keep adding each other. On `no-path` the code then never finishes.

### Cost

With `n` currencies and `m` quotes, each currency is taken at most once and each of the `2m` arrows is followed at most once. That is O(n + m) time. The arrows, the amounts and the line take O(n + m) space.
