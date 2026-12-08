## Double and add each bit

Read the list from the head to the tail. Each bit read later sits one place further left than the bits before it. Moving every digit one place left is the same as doubling the number built so far. So for each node, double the running total and add the node's bit. Start the total at 0.

Walk through the list `1, 0, 1, 1`, which is 1011 in binary:

| Node | Bit | Total before | Doubled | Total after |
|---|---|---|---|---|
| 1 | 1 | 0 | 0 | 1 |
| 2 | 0 | 1 | 2 | 2 |
| 3 | 1 | 2 | 4 | 5 |
| 4 | 1 | 5 | 10 | 11 |

The answer is 11.

The loop visits each node once, so the time is O(n) for n nodes. Only one running number is kept, so the space is O(1).
