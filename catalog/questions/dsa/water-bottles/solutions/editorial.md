## Play out the trades

The bottles you start with are easy to count. The hard part is the rest: a bottle you trade for leaves an empty too, and that empty helps pay for another trade.

The simplest way is to do what the question says. Drink everything, then look at the pile of empties. Trade as many as you can, drink the new bottles, and put their empties back in the pile. Stop when the pile is smaller than `num_exchange`.

The picture below runs this on the fourth example, 11 bottles at 3 empties a trade. Watch the green bottles: each comes back in a lower row as an empty.

<figure data-figure="play-trades"></figure>

It is correct, because trading early never costs you anything. Every trade has the same price, so waiting can't make a later one cheaper.

**The trap is trading only once.** With 10 bottles at 2 empties a trade, the first round buys 5 bottles, for 15 in all. Their empties buy more, and the answer is 19.

Each round shrinks the pile by at least a third. With `n` for `num_bottles`, that is O(log n) rounds, so O(log n) time and O(1) space.

## Count the trades

The rounds are hard to count because new empties keep joining the pile. But every trade adds exactly one. So we can keep that one apart from the others.

Put one empty aside before the first trade. Each trade uses the empty put aside and `num_exchange - 1` from the rest of the pile. Drink the new bottle, and its empty becomes the next one put aside. So the rest of the pile only ever shrinks, by `num_exchange - 1` each time.

The picture below shows this on the third example, 20 bottles at 5 empties a trade. Watch the first column: after the first row, every empty in it was bought by the row above.

<figure data-figure="count-groups"></figure>

So the number of trades is one division, rounded down:

`trades = (num_bottles - 1) // (num_exchange - 1)`

Each trade gives one more bottle to drink, so the answer is `num_bottles + trades`.

### Why it is exact

A trade is possible when the pile holds at least `num_exchange` empties. That is the one aside, plus at least `num_exchange - 1` in the rest. So we can trade exactly as long as the rest still holds a full group. With one bottle, the rest is empty and there are no trades.

### Two traps

**Forgetting the one put aside.** Dividing `num_bottles` itself by `num_exchange - 1` can count a trade too many. With 4 bottles at 3 empties a trade, it finds 2 trades. But the first trade leaves 1 + 1 = 2 empties, which is too few for a second. The answer is 5, not 6.

**Dividing by `num_exchange`.** That forgets the empty each trade gives back. With 10 bottles at 2 empties a trade, `9 // 2` finds only 4 trades, but there are 9.

### Cost

Two subtractions, one division and one addition, whatever the input. That is O(1) time and O(1) space.
