## Multiply the last k numbers on each query

One product is easy. The hard part is thousands of questions about one growing stream, each with its own `k`.

The simplest way is to keep every number and do nothing until a query comes. Then multiply the last `k` numbers, starting from 1.

The picture below runs the third example, one query per step. Watch the last three rows: the same numbers are multiplied again for each one.

<figure data-figure="every-window"></figure>

It is correct, because each query reads exactly its own window, the last `k` numbers. But a window can be the whole stream. With 20,000 numbers and 20,000 queries, that can reach 400 million multiplications. A query takes O(k) time, and the stream takes O(n) space.

## Running products that restart at each zero

A window always ends at the newest number. So the product of everything so far is our window, times whatever came before it. If we know that earlier product too, one division leaves the window.

We do know it. It was the product of everything at an earlier moment, exactly `k` numbers ago. So we keep them all: after each `add`, store the last product times the new number. The list starts with 1, the product of no numbers.

`get_product(k) = newest product ÷ the product k places back`

A zero breaks this. Every product after it would be 0, and 0 can't be divided. So when a zero arrives, we drop the list and start again from 1. If there is no entry `k` places back, the window holds that zero, and the answer is 0.

The picture below makes the same calls. On a query, watch the orange numbers: they are inside the blue product, and the division takes them out.

<figure data-figure="divide-out"></figure>

The last query reached back to the zero without looking at the stream at all. The length of the list was enough. Stored products like these are called prefix products.

### Why it's correct

The list always covers the numbers since the last zero, or since the start if there was none. Say there are `m` of them, so the list has `m + 1` entries.

If `k` is at most `m`, the window is all inside that part. Its product times the product before it is the newest entry. No number there is zero, so the division is allowed, and it leaves no remainder.

If `k` is more than `m`, the window reaches the zero, so its product is 0. In the code, `start` is `m - k`, the position of the entry to divide by. Below 0, there is no such entry.

The trap is keeping one list for the whole stream. On `3, 0, 4, 5`, that list is 1, 3, 0, 0, 0. The last two numbers multiply to 20, but the code divides 0 by 0 and stops. The restart is what keeps 4 and 5 readable.

### Cost

An `add` does one multiplication. A query does one check, two reads and one division. Both are O(1), whatever `k` is. The list holds one entry for each number since the last zero, plus the 1, so it takes O(n) space.
