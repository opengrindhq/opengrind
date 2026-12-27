## Price map and a checkout counter

A checkout asks two separate things. What does this basket cost? And is this customer one of the lucky ones? The basket can't answer the second question, because every call looks the same.

### The cost of a basket

A line on a bill gives a product ID and an amount. The price is in another list, and we don't know where.

We could search the shop's list for every line. With 200 products and a bill of 200 lines, that is up to 40,000 checks for one customer. The shop's list never changes, so we would repeat the same search all day.

So do that work once, in the constructor. Store each price under its product ID, in a hash map: a table that goes straight from a key to its value. The key here is the product ID. Now each line reads one price.

The picture below adds up the bills of the third example, one line at a time. Watch customer 1: the bill starts with product 80, which the shop lists last. The order on the bill doesn't matter, because the ID leads to the price.

<figure data-figure="price-by-id"></figure>

### Who gets the discount

Customers come in rounds of `n`, and the last one in each round gets the discount. To know where a customer stands, we need only their number. So keep one count, `served`, and add 1 at the start of each call.

A customer ends a round when `served` divides by `n` with nothing left over. In code that is `served % n == 0`, the modulo operator. No earlier bill matters, so we keep none.

The picture below plays the same six customers. Each column is headed by what is left over. Watch where the green cells fall: always in the column with nothing left over.

<figure data-figure="every-nth"></figure>

### Why it's correct

`served` goes up by exactly one for each call, before we use it. So during a call it is that customer's number. The multiples of `n` are `n`, `2n`, `3n` and so on, which are exactly the customers the shop rewards. Everyone else pays the full sum.

The tempting shortcut is to check whether `served` has reached `n`. That is right up to customer `n`, and then the discount never switches off. The picture below runs it with `n = 2`. Watch customer 3.

<figure data-figure="keeps-going"></figure>

Two smaller slips are common:

- **Counting too late.** If you test `served` before adding 1, the first customer is tested with 0. Zero is a multiple of everything, so the first customer gets a discount.
- **Taking the wrong percent.** With 20 percent off, the customer pays 80 percent. Multiply by `100 - discount`, not by `discount`.

In C++ and Java, keep the bill in a `double`. A bill can reach 200 million, and multiplying that by a percent no longer fits a 32-bit integer.

### Cost

The constructor stores `p` prices once, which takes O(p) time. A checkout with `L` lines reads `L` prices and does one division, so it takes O(L) time. The map holds one entry for each product, so the space is O(p). The count is a single number, however many customers come.
