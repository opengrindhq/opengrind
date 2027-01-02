## Add each transaction up to the index

The list tells us how much the balance changes. It never tells us what the balance is. We have to work that out, and decide which transactions count.

Start with what the wallet itself does. It holds 0, and it applies the transactions one at a time, in order. The balance after each one is the last balance plus that transaction.

So keep one number, `balance`, starting at 0. Add `transactions[0]`, then `transactions[1]`, and so on. After adding `transactions[index]`, stop and return `balance`.

The picture below runs this on the first example, where `index` is 2. Watch the bracket: `balance` is always the sum of the transactions under it.

<figure data-figure="carried"></figure>

A sum that grows by one number at a time is called a running total. The sum of a list from its start through some position is called a prefix sum. Here the answer is one prefix sum.

### Can we do less work?

This is the brute force, and it is also the best we can do. Each transaction up to the index can change the answer, so each one has to be read. The only work to save is after the index: we never look there.

### Why it's correct

Before the first transaction, `balance` is 0, as the wallet is. Each step changes both by the same amount, so they stay equal. We stop right after position `index`, so its transaction is counted and no later one is.

### Ways to get it wrong

**Keeping the balance at zero or above.** A real wallet may refuse to go below zero, but this one doesn't. The picture below runs that version on the second example.

<figure data-figure="floored"></figure>

It returns 17, but the answer is 12. Money taken out below zero still has to be paid back by later transactions.

**Stopping one short.** A loop often stops before its end value. In Python, `range(index)` stops before `index`, so the first example gives 30, not 60. Use `range(index + 1)`, or `i <= index` in the other languages.

**Returning 0 for index 0.** The first transaction is already applied by then. For `transactions = [3, 4, 5]` and `index = 0`, the answer is 3.

**Adding the whole list.** The first example's five transactions add up to 0. The last two come after the index, so they don't count.

### Cost

There is one addition for each position from 0 through `index`. In the worst case that is the whole list, so this is O(n) time. Only `balance` and the loop's position are stored, so it is O(1) space.

The balance stays within a billion of zero, because 100,000 transactions of 10,000 add up to that. It fits in a 32-bit integer.
