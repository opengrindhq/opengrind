## Pattern

Finding the rows on one side of a link that have no partner on the other side.

## Key insight

A rider with no rentals has nothing to match. So you must ask, for each rider, whether any rental names them. A rental with no rider cannot match anybody, and it must not spoil the answer for anyone else.

## Questions that lead there

1. In the example, which riders should come back, and which rentals are linked to them?
2. Take Bo. How many rental rows name Bo, and what does that count tell you?
3. Now take Ada. Does any rental name Ada? What would make her drop out of the answer?
4. Look at the rentals table. Can a rental row name no rider at all? What would that row do to a test that asks whether a rider_id is in a list?
5. If you check each rider on its own, does a rental with no rider ever change a rider's answer?
6. Which riders are left once you remove every rider that some rental names?
7. Compare Dana with Eli. What separates the one who belongs in the answer from the one who does not?

## Traps

- **Testing against a list that holds an empty value.** They ask whether a rider is absent from a list of rider values. Ask: what does your test say when one value in that list is empty? Let them run `null-rider-rental`.
- **Counting rows after a join.** They join and count, and a rider with no rentals still gets a joined row. Ask: how many rows does Dana give after the join? Let them run `no-rentals`.
- **Keeping the riders who rented.** They use an inner join, which keeps only riders with a rental. Ask: which riders does an inner join keep? Let them run `all-rented`.

## Prerequisites

- Filtering rows with WHERE.
- Matching rows across two tables on a shared key.
- What NULL means, and why a comparison with NULL is never true.
- Grouping rows and counting them.
