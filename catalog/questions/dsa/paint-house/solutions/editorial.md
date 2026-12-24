## Try every painting

The hard part is that a cheap colour for one house can make the next house expensive. You can't see that from the first house alone.

The picture below shows it going wrong. Each house takes its cheapest colour that the house before it didn't take. Watch what house 1 has to pay.

<figure data-figure="greedy"></figure>

So no colour is safe to pick by its own cost. The simple fix is to try them all. Give the first house each of the three colours. Each later house then tries the two colours that differ from the house before it.

Each house asks one question: given the colour of the house before, what is the least cost from here to the end? For each colour it may take, add that colour's cost to the answer from the next house. Keep the smallest sum. The last house just takes the cheapest colour it may have.

Step through the picture on the first example. The orange boxes ask a question that was already answered.

<figure data-figure="every-painting"></figure>

This is correct, because every allowed painting is one route down the tree. It is also slow. Each house after the first doubles the number of paintings, so 100 houses have far too many.

That is O(2ⁿ) time for `n` houses. The recursion goes one call deep per house, so it takes O(n) space.

## Three running totals

The tree repeats work because a house only cares about the colour just before it. There are three colours, so each house has only three different questions. We can answer each one once, going along the row.

For each house, keep three totals: the least cost of every house so far, if this house is red, blue or green. Say the next house is red. Then the house before it was blue or green. Whichever it was, the red cost is added at the end, so only the smaller of those two totals can win:

- red total = red cost + the smaller of the previous blue and green totals

Blue and green work the same way. Step through the picture on the first example. The crossed-out total has the same colour as the new one, so it can't be used, even when it is the smallest.

<figure data-figure="totals"></figure>

### Why nothing is missed

Take the best painting that ends with a red house. Remove that house, and what is left ends in blue or green. It must be the cheapest one ending in that colour. If a cheaper one existed, we could swap it in, and the red house would still be allowed.

So three totals hold everything the next house needs. This is dynamic programming: each answer is built from smaller answers that are already final.

Two mistakes break it:

- **Using the smallest of all three totals.** That lets two neighbours share a colour. On `[[1, 20, 20], [1, 20, 20]]` it gives 2, but the answer is 21.
- **Replacing a total too early.** All three new totals read the old ones. If red is replaced first, blue reads the new red. On the first example that gives 10, but the answer is 5.

### Cost

Each house takes the same few steps, so `n` houses take O(n) time. Only the last three totals are kept, so the space is O(1).
