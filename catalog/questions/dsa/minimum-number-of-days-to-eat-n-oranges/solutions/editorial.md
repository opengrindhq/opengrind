## Fill a table for every pile up to n

Let `days[p]` be the fewest days for a pile of `p` oranges. Fill the table from the smallest pile up. A pile can turn into a smaller one in three ways: eat one orange, halve it when it is even, or cut it to a third when it divides by 3. Take the best of those and add one day. This is correct, but the table has n entries, which is 2 billion for the largest input. O(n) time and O(n) space.

## Recursion on halves and thirds, remembering each pile

Only two plans matter from a pile `m`. Plan one: eat `m % 2` oranges one at a time so the pile is even, then halve it. Plan two: eat `m % 3` oranges so the pile divides by 3, then cut it to a third. Each plan costs its leftover days plus one day for the bite. Take whichever plan is faster.

Each plan lands on `m // 2` or `m // 3`, so the piles that ever come up are n divided by some product of 2s and 3s. Remember the answer for each pile and every pile is worked out once. Below 2 billion there are only a few hundred such piles. O(log² n) time and space.

Take n = 16. From 16 the halving plan costs 0 leftover days and then 8 needs 4 days, so 16 needs 5. The third plan eats one orange and then needs days(5) = 4, which is 6 days in all. The table for the piles that come up:

| Pile | Best days | Plan |
|---|---|---|
| 1 | 1 | eat the last one |
| 2 | 2 | halve, then 1 |
| 4 | 3 | halve, then 2 |
| 8 | 4 | halve, then 4 |
| 16 | 5 | halve, then 8 |
