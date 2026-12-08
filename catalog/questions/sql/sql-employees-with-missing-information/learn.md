## Pattern

Finding the keys that appear in one of two tables but not in the other, where each table can be missing keys the other has.

## Key insight

A rider can be missing from one table, from the other, or from neither. Test each direction on its own, then put the two lists together. A rider in both tables fails both tests, so it never appears.

## Questions that lead there

1. Take rider 1 in the example. Which table holds it, and which table does not?
2. Rider 5 is in only one of the tables. Does a plain join between the two keep it? Why or why not?
3. Look at rider 2. It appears in both tables. What should happen to it in the answer?
4. How would you find the riders in the profiles table that have no row in the balances table?
5. Now find the riders in the balances table that have no profile. Is that the same test run the other way?
6. A rider has a balance row but the amount is blank. Is the row still there? Should the rider count as present?
7. Once you have both lists, how do you return one sorted answer with each rider only once?

## Traps

- **Checking one direction only.** They keep the riders missing from one table and forget the other. Ask: "What about rider 5, which is only in the balances table?" Let them run `only-balances`.
- **Testing the value, not the row.** They treat a blank balance as a missing row. Ask: "Does the row exist when balance_pence is blank?" Let them run `null-balance`.
- **Keeping riders in both tables.** They use a plain join, which returns the shared ids. Ask: "What does a plain join return for rider 2?" Let them run `identical-tables`.

## Prerequisites

- Joining two tables on a shared key.
- Keeping rows that have no match on the other side.
- Telling a missing row apart from a NULL value.
- Sorting a result by one column.
