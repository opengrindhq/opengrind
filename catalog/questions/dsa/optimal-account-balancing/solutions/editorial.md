## Net the balances, then group them

First forget who paid whom. Add up each person's balance: money received counts plus, money paid counts minus. People with a zero balance take no part. The rest are the people who must settle.

Any group of people whose balances add to zero can settle among themselves with one fewer payment than they have people. A group of 3 needs 2 payments, for example. And splitting the people into more zero-sum groups always saves payments. So the answer is the number of people who must settle, minus the largest number of disjoint zero-sum groups that can cover them.

To find that largest number, try every subset of the people. For each subset, record its total balance, and whether it adds to zero. The best count for a subset is the best count for any smaller subset with one person removed, plus one if the whole subset adds to zero. With at most 12 people, there are at most 4096 subsets, and each has at most 12 people to check. Time is O(2^k * k) for k people, and space is O(2^k).

## Walkthrough

Take payments 0 to 1 of 10, and 2 to 0 of 5. Person 0 paid 10 and was paid 5, so their balance is minus 5. Person 1 is owed 10. Person 2 owes 5. Three people must settle, and their balances add to zero, so they form one group. The answer is 3 minus 1, which is 2 payments.
