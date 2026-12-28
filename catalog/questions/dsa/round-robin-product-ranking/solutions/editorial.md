## Visit every company in every round

Ordering one company's products is a plain sort. The hard part is the turns, because companies run out at different times.

Sort each company from highest to lowest. Now its place in the list says when each product is taken. The first round takes everyone's place 0, and the next round takes everyone's place 1.

So go place by place, and visit every company in order. If a company has a product at that place, take it. If not, skip it. The number of rounds is the length of the longest company.

The picture below runs this on the fourth example. Each step reads one column. Watch the red places, where a visit finds nothing.

<figure data-figure="every-visit"></figure>

The order is right: 6, 8, 9, then 4, 5, then 2, then 1. But 5 of the 12 visits found nothing.

### Why the rounds can't stop early

It is tempting to stop when some company has nothing left. Python's `zip`, which steps through several lists together, does exactly that. The picture below shows it on the first example, where company 1 runs out first.

<figure data-figure="stop-at-shortest"></figure>

The longer companies lose their last products. On `companies = [[5, 4, 3], [9]]` this returns 5 and 9, and drops the 4 and the 3.

### Cost

Let P be the total number of products, C the number of companies, and R the most products one company has. Sorting takes O(P log P) time, and the visits take O(C × R).

The visits can cost far more than the products. Suppose one of 1,000 companies has 99,000 products. Then 99 million visits take at most 100,000 products. The sorted copies and the answer take O(P) space.

## Sort each company, then take turns in a queue

A company with nothing left never gives a product again. So stop visiting it.

Keep a queue, a line where companies leave from the front and join at the back. At the start, every company that has products joins, in index order. Then repeat one move:

1. Take the company at the front.
2. Take its next product. A count for each company, `taken`, says which one that is.
3. If the company still has products, it rejoins at the back.

The picture below runs this on the same companies. Watch what happens to each company after it gives a product.

<figure data-figure="take-turns"></figure>

The answer is the same, in 7 turns instead of 12 visits. Company 0 gives its only product and is never visited again. At the end, company 1 is alone and takes turn after turn.

### Why the order is right

A company that rejoins stands behind everyone still waiting for this round. So each company gets one turn before anyone gets a second. Companies also rejoin in the order they left, so index order holds in every round.

Nothing is lost, because a company leaves for good only when all its products are taken. And whoever is at the front always has a product to give. That is why a company with no products must not join at the start. In the second example, company 1 is empty, and reading its first product would fail.

### Cost

Each turn takes one product and does constant work, so all the turns take O(P) time. Sorting is now the largest part, so the total is O(P log P). The sorted copies, the queue and the answer take O(P) space. An empty company adds only a little: one empty list and one count.
