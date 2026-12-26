## Pattern

Check one target day by filling its coins with sale candies, then binary search over the days, because a day that works means every later day works too.

## Key insight

Each candy bought at the sale price saves one coin, so with K candies day X needs at least 2K − X sale candies. A sale candy is paid with one coin that arrived by its sale day. Filling the coins from the last one back fits the most of them: at the earliest coin left free, every candy that could use it or a later coin already has one, and every earlier coin is taken. Waiting a day needs one sale candy fewer and never makes fewer fit, so one check settles a whole side of the range.

## Questions that lead there

1. Show `question`. If every candy cost 2 coins, on which day could you buy them all? What does one sale candy save?
2. On a target day X, how many coins have arrived? So how many sale candies do you need?
3. A candy costs 1 coin only on its sale day. Which coins can pay for it?
4. Which coins would you give out first? Show `fill-coins`, then step through it.
5. Why did coins 6 and 7 stay free, and could any other way have fitted more?
6. With that check, what is the simplest way to find the earliest day? Show `each-day`, then step through it.
7. The answer can be 20 million. If one day works, what do you know about the next one? Show `one-split`.
8. So what does one check in the middle tell you? Show `halve-days`, then step through it.
9. When a day works, why does `hi` stay on it and not move past it?
10. What if you counted every candy of a kind as a sale candy? Show `early-sale`, then step through it.

## Traps

- **Counting every candy of a kind as a sale candy.** Ask: "On day 1 you have one coin. How many candies can you buy that day?" Let them run `count-all-trap`.
- **Counting one candy per offer.** Ask: "A sale runs all day. How many candies can one offer cover?" Let them run `one-sale-per-offer-trap`.
- **Using a sale after the target day.** Ask: "The sale is on day 10. Can it help you finish by day 4?" Let them run `one-late-offer`.

## Prerequisites

- Binary search over a range of answers.
- Greedy choices: taking the choice that leaves the most room for the rest.
