## Two heaps, match from the top

The matching rule is simple. The hard part is the size: one batch can hold a billion orders, and the backlog can hold 100,000 batches.

### Search the whole backlog

First, never handle orders one at a time. All orders in a batch share a price, so two batches can match in one go. They fill the smaller of the two amounts.

The simplest way then keeps the waiting batches in a list. For each match, scan the list for the cheapest sell, or the highest buy. That is correct. But every new batch may scan everything that waits, so 100,000 batches can take billions of looks. That is O(n²) time.

### Only the best price matters

A new buy batch wants the cheapest sell. If even that one costs too much, every other sell does too. So one look at the best price settles it, and the rest of the backlog can be ignored.

A heap keeps its best item on top, and adds or removes one in O(log n). We need two:

- the waiting sells in a min-heap, with the cheapest on top
- the waiting buys in a max-heap, with the highest on top

For each new batch, look at the top of the other side's heap:

1. If its price is acceptable, fill the smaller of the two amounts. Take that away from both.
2. If the waiting batch is now empty, remove it from its heap. If some of it is left, it stays on top.
3. Repeat until the new batch is used up, the other side is empty, or the top price is not acceptable.
4. Whatever is left of the new batch joins its own side's heap.

The picture below runs this on the fourth example. The shaded cells are the prices the new batch accepts. Green is a fill, red is a refusal, and teal is a batch that joins. Watch the last batch: it uses up one sell batch, then takes part of the next.

<figure data-figure="ladder"></figure>

### Why it is correct

Each match uses the exact order the rule asks for, because the top of the heap is the best price. Batches at the same price can go in any order, since only the count is returned.

Filling many orders at once is safe too. Until one of the two batches runs out, every order would meet the same pair of prices.

After each batch, every waiting buy is priced below every waiting sell. Otherwise those two would have been filled. That is a good check on your code, and it catches the most common mistake: matching only once.

<figure data-figure="one-match"></figure>

A buy at 10 and a sell at 6 can't both be waiting. An `if` where the loop should be leaves them there.

### Cost

Every pass of the matching loop removes a waiting batch or ends the loop. A batch joins once and leaves at most once. So there are at most about `2n` passes, each with O(log n) heap work. The total is O(n log n) time, whatever the amounts are. The heaps and the amounts take O(n) space.

Take the remainder only at the end, on the final sum. The amounts must stay exact while batches match. The sum can reach 10^14, so use a 64-bit integer for it.
