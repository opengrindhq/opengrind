## Net each person's position

Paying every debt as written always works. It also moves too much money, because some people only pass on what they receive. The hard part is seeing which money never had to move.

A first try is to cancel debts between two people. If one owes 9 and the other owes 4 back, only 5 is left. That is right for two people, but not for more. The picture below tries it on three people who owe each other in a loop.

<figure data-figure="pair-by-pair"></figure>

No two of them owe each other both ways, so nothing cancels and the total is 6. Yet 2 is enough. Person 1 receives 2 and pays out 3, so overall they pay 1. Person 2 receives 3 and pays out 1, so they should gain 2. Person 0 pays out 2 and receives 1, so they pay 1 overall too. If persons 0 and 1 each pay person 2 one, everyone is settled.

So who owes whom doesn't matter. What matters is one number for each person: what they are owed minus what they owe. This is called a net balance.

Each debt changes two balances. It leaves the balance of the person who owes it and joins the balance of the person it is owed to. The picture below reads the first example one row at a time. Watch person 1: they are owed 5 and owe 2, so they end at 3.

<figure data-figure="balances"></figure>

Now add up only the balances above zero. The next picture does this on the finished balances, and the total is 6.

<figure data-figure="must-receive"></figure>

### Why it is the smallest total

**No plan can pay less.** A person at 3 must gain 3, so at least 3 has to be paid to them. The same holds for everyone above zero. One payment arrives at one person, so it can't count for two of them.

**That much is enough.** Every debt is taken from one balance and added to another, so all the balances add up to zero. The people below zero therefore owe exactly what the people above zero are owed. Let someone below zero pay someone above zero, until one of the two reaches zero. Then repeat. No payment is passed on, so the total is exactly the sum we added up.

In the first example, person 0 pays 1 to person 1. Person 3 pays 2 to person 1 and 3 to person 2. That is 6 in total.

Two mistakes are easy to make here. Adding every debt in the grid counts money that cancels: `two-equal-debts` gives 10, not 0. Adding the size of every balance, below zero as well as above, counts each payment twice. On `max-single-debt` that gives 200,000, not 100,000.

### Cost

The grid has `n × n` amounts, and each is read once with constant work. Adding up the balances is one more pass over `n` people. So the time is O(n²). Every amount can change the answer, so none can be skipped. The extra space is one balance for each person, O(n).
