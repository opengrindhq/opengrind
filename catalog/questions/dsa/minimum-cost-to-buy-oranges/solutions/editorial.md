## Try every packet order

The hard part is that no packet is a safe first pick. The lowest price for each kilo looks like a good rule. The picture below runs it on 6 kg, with prices 3, 3, 4, -1 and 6.

<figure data-figure="gap"></figure>

So we try every packet that fits as the first one. After it, the same question remains for fewer kilos. The cost is this packet's price plus the lowest price for the kilos left. We keep the lowest total. For 0 kg there is nothing to buy, so it costs 0.

A packet priced -1 is not sold, so we skip it. If no packet can finish a weight, that weight can't be bought, and its answer is -1.

Step through the picture, which buys 8 kg with prices -1, 6, -1 and 2. Purple is the weight being priced, and blue is what the packet leaves. Watch for the two orange boxes. Both ask for the lowest price of 4 kg, and the second is worked out from scratch.

<figure data-figure="tries"></figure>

This is correct, because every purchase has some first packet, and we try them all. It is also slow. With every size sold, each extra kilo can double the number of orders. That is O(2^w) time, and the calls go up to `w` deep, so space is O(w).

## Lowest price for each weight

The lowest price for 4 kg doesn't depend on how we came to need 4 kg. So work it out once and keep it. There are only `w + 1` weights to know about, from 0 to `w`.

Keep a row of boxes, where `best[x]` is the lowest price for exactly `x` kg. For each weight, ask which packet was bought last. Look back by its weight, and add its price to that box. The box we look back at is always lighter. So filling from light to heavy means it is already final.

Step through the picture. Each step settles one purple box. An arrow comes from the blue box one packet back. Crossed-out boxes are weights that can't be bought.

<figure data-figure="boxes"></figure>

Watch box 8. It reads box 4, which already holds a 4 kg packet, and buys another. That is how a type can repeat.

Working out small answers once and building larger ones from them is called dynamic programming. This one is the unbounded knapsack: "unbounded" because packets never run out.

### Why nothing is missed

Take the purchase with the lowest price for some weight, and remove any one packet. What remains must have the lowest price for the kilos left. If a lower one existed, we could swap it in and pay less. We try every sold packet as the one removed, so the lowest price is always among them.

### Near-misses

- **Buying each type once.** With prices 1 and 9, two 1 kg packets make 2 kg for 2. Without repeats the answer comes out as 9.
- **Reading -1 as a price.** With prices 2 and -1, 3 kg seems to cost 1. The real answer is 6.
- **Returning the mark.** `INF` marks a weight that can't be bought. It must turn into -1 at the end, as for 7 kg with prices -1, 6, -1 and 2.

A price of 0 needs no special care. It adds nothing to the total.

### Cost

Each of the `w` weights tries all `n` packets once. That is O(n · w) time, at most a million steps. The boxes take O(w) space.
