## Try every order

Whether a transaction can be done depends on what came before it. The same batch is easy in one order and impossible in another. Our start has to survive all of them.

The simplest way is to walk every order. Before each transaction, we know how far down the money is. The start it needs is that amount plus its cost. An order needs the largest of these, and the answer is the largest over all orders.

The picture below does this for the second example. The upper grid walks one order, and the lower grid keeps what each order needs. Watch where the loss, 5 with no cashback, stands in the orders that need the most.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `n` transactions have n! orders, and 12 of them already give about 479 million. Each order takes `n` steps, so the time is O(n! × n). The space is O(n), for one order.

## Check each one after the other losses

The order that needed the most had the loss right before the large cost, and the gain last. A loss done first leaves less money for what follows. A gain done first leaves more.

So pick one transaction and ask when it is hardest to do. That is after every other loss and before any gain. If the start covers that moment, it covers this transaction in every order.

The picture below checks each transaction of the fourth example this way. Blue boxes are the losses before it. Orange boxes are its own cost.

<figure data-figure="hardest-moment"></figure>

The longest row reaches 10, so a start of 10 is enough. Nothing less is, because that row is a real order: `[4, 1]`, `[3, 1]`, `[5, 4]`, and the gain last.

This adds up the other losses again for every transaction. That is O(n²) time, about 10 billion additions for 100,000 transactions. The list of losses takes O(n) space.

## Add the losses, then the best cover

Look at one cost on its own. It has two parts. The **loss** is what never comes back, `cost - cashback`, or 0 for a gain. The **cover** is the rest, the part its cashback returns: `min(cost, cashback)`.

Now a row of the last picture reads differently. It was the other losses plus this cost. Split the cost, and it is the other losses, plus this loss, plus this cover. That is every loss in the batch, plus one cover.

All rows share the same total of losses, so only the cover differs. The row that needs the most is the one with the largest cover. One pass finds both numbers.

The picture below runs that pass. Blue boxes add up. The green part is only ever replaced by a larger one.

<figure data-figure="loss-and-cover"></figure>

### Why it's correct

The start is enough: no transaction can face more than all the losses and its own cover. It is also the least: do every other loss first, then the transaction with the largest cover, and exactly that much is needed.

Moving one transaction in the order and asking what gets worse is called an exchange argument. Here it shows which order to fear without trying them all.

### Mistakes to avoid

Adding the largest cost on top of all the losses counts one loss twice. On `[[9, 4], [3, 1], [8, 8]]` the losses are 5 and 2. The cost 9 already holds its own loss of 5, so 7 + 9 = 16 is too much. The covers are 4, 1 and 8, and the answer is 7 + 8 = 15.

Letting a gain cancel a loss gives too little. On `[[3, 1], [0, 4]]` the gain may come second, so the start must still be 3.

The answer can reach 100,000 × 10^9 = 10^14, so C++ and Java need a 64-bit total.

### Cost

One pass with constant work for each transaction is O(n) time. Two numbers are kept, so the space is O(1).
