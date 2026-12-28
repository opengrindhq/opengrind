## Trade as soon as the empties allow it

The bottles you start with are easy to count. The hard part is the trades. Each one costs more than the last, yet each one also hands you a bottle that becomes an empty again. Should you trade right away, or save your empties for later?

You could try every order of drinking and trading. But most of those orders end up the same, because the price doesn't depend on when you trade. The first trade costs `num_exchange`, the second one more, the third one more again. Wait as long as you like, and the next price stays the same.

So waiting saves nothing, and every trade adds one drink. Drink everything first, so that all your bottles are empties. Then trade whenever the pile covers the price, and drink the new bottle at once.

One trade does three things:

- It takes `price` empties out of the pile.
- It gives one bottle to drink, and that bottle's empty goes back in the pile.
- It raises the price by one.

The picture below runs this on the fourth example, 11 bottles with a first price of 2. Every row is one trade, and each row needs one more empty than the row above. Watch the green bottles: they come back in lower rows as empties.

<figure data-figure="trade-rows"></figure>

Playing a process out step by step like this is called simulation. Taking each trade as soon as it is possible makes it a greedy choice.

### Why it is correct

Each trade adds exactly one drink. So the answer is `num_bottles` plus the number of trades, and we want as many trades as possible.

The prices come in a fixed order, so no plan can skip a costly trade or make a cheap one twice. Before any trade, the pile is largest when every bottle has been drunk, and that is how we play. If our pile can't cover the next price, no other plan's pile can.

### The trap: forgetting the new empties

It is easy to count the new bottle as a drink and forget that it is also an empty. The picture below makes that mistake on the same example.

<figure data-figure="forgotten-empties"></figure>

It stops at 14, one short. The smallest case is just as clear: 4 bottles with a first price of 2 give 6 drinks, but this mistake finds 5.

Two smaller slips give wrong answers too. The loop must run when the pile equals the price: 7 bottles at a price of 7 allow one trade. And the price goes up after you pay, not before.

### Cost

The loop runs once for each trade, so how many trades can there be? The picture below shows the pile before each one.

<figure data-figure="pile-shrinks"></figure>

A trade shrinks the pile by the price minus one. That loss grows by one each time. After `t` trades the losses add up to at least 0 + 1 + 2 + … + (t − 1), about t² / 2. They can't add up to more than `num_bottles`.

With `n` for `num_bottles`, that means O(√n) trades, so O(√n) time. Even 100 bottles at a first price of 1 allow only 14. We keep a few numbers, so it is O(1) space.
