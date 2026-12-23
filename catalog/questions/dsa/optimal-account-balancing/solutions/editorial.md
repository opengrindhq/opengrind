## Net the balances, then find the most groups

There are countless ways to settle a set of debts. Anyone can pay anyone, in any amount. The hard part is knowing when no shorter way exists.

### Only the balances matter

Forget who paid whom. For each person, add what they received and take away what they paid. Above zero, they owe that much back. Below zero, they are owed it.

The picture below counts the payments of the fourth example one at a time. Watch person 4, who passes on exactly what they received. Their balance returns to zero, so they need no payment at all.

<figure data-figure="net"></figure>

### The first idea: settle in order

Take the people who owe and the people who are owed, both in number order. Pay as much as you can between the first two, then move past whoever is finished.

<figure data-figure="in-order"></figure>

That took 3 payments, but 2 are enough. Person 0 owes 3 and person 3 is owed 3. Persons 1 and 2 match in the same way, at 5.

A brute force would fix this by trying every person who owes with every person who is owed, at every turn. It is correct, but the number of orders explodes as people are added.

### Every group saves a payment

Look at what the payments join together. To connect `m` people, you need at least `m - 1` payments. The balances of people joined this way must add to zero, because no money enters or leaves.

It also works the other way. Any `m` people whose balances add to zero can settle in `m - 1` payments or fewer. Each payment finishes at least one person, and the last finishes two.

So each separate group saves one payment. With `k` people whose balance isn't zero, the answer is `k` minus the most zero-sum groups they can be split into.

### Count the groups for every choice of people

Give each choice of people a number, with one bit for each person. Such a number is called a bitmask. Four people make 16 choices, numbered 0 to 15.

For each choice, keep `best`, the most zero-sum groups you can pick from those people without using anyone twice. Smaller choices come first, so their answers are ready:

- Leave out one person at a time, and take the largest `best` among the choices that remain.
- If the whole choice adds to zero, add one.

The picture below fills `best` for the four people left. A row whose count stays at 0 gets no step of its own. Watch row 15, which finds one group in a smaller choice and then closes a second.

<figure data-figure="groups"></figure>

### Why it is correct

If a choice doesn't add to zero, someone in it is in no group. Leaving that person out loses nothing, and the method tries leaving out everyone.

If it does add to zero, a best split uses everybody, since any people left over would add to zero too. Leaving out one person breaks only that person's group. So the count is one more than the best smaller choice.

The test `in-order-trap` catches the first idea: it returns 3 where 2 is right.

### Cost

There are `2^k` choices, and each looks at up to `k` people. That is O(2^k × k) time. With at most 12 people, it is about 49,000 small steps. Keeping a sum and a count for each choice takes O(2^k) space.
