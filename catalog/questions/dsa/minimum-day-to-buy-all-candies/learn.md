## Pattern

Search over the answer day, with a greedy check that asks whether the coins that arrive by that day can pay for every candy.

## Key insight

A candy at the normal price costs 2 and can wait until the target day, so the only timing that matters is for sale candies. A sale candy bought on day d uses one of the coins that arrived by day d. Filling coins from the latest one backward is safe, because a sale that works for a later coin also works for an earlier one. A day that works makes every later day work too, so the first working day can be found by halving the range.

## Questions that lead there

1. If every candy cost 2, what day would you need? What does a sale save you?
2. A sale only applies on its own day. What does that say about when a sale candy must be paid?
3. How many coins are there on day 1? How many sale candies can you pay for that day?
4. Pick one target day. Which sale days up to it can you use, and how many coins arrive by each one?
5. Why does filling the latest coin first lose nothing?
6. If one day works, does a later day work too? What does that let you do?

## Traps

- **Counting every sale candy as cheap.** Ask whether one coin on day 1 can buy many candies. Let them run `count-all-trap`.
- **Treating one offer as one candy.** Ask how many candies one all-day sale can cover. Let them run `one-sale-per-offer-trap`.

## Prerequisites

- Binary search over a range of answers.
- Greedy reasoning about which choice can be made now without losing later.
