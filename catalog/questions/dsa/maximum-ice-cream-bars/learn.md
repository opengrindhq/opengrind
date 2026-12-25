## Pattern

Greedy choice in price order, with a counting sort to get the order without comparing bars.

## Key insight

The k cheapest bars never cost more than any other k bars. So buy from the lowest price up. Prices are small integers, so one counter per price already gives that order.

## Questions that lead there

1. Show `question`. Does a dear bar add more to the answer than a cheap one?
2. What if the buyer takes the bars as listed? Show `listed-order`, then step through it. Where did the coins go?
3. If you could buy only one bar, which one leaves the most coins? What about two bars?
4. Show `price-order`, then step through it. At the last step, why can no other group of five bars fit the budget?
5. What does the sort cost for 100,000 bars?
6. Prices are integers from 1 to 100,000. How could you get the bars in price order without comparing them? Show `count`, then step through it.
7. Two bars have the same price. Does it matter which one you buy?
8. At one price, which two numbers limit how many bars you buy? Show `spend`, then step through it.
9. At price 4, the coins cover only one of the two bars. Why can the loop stop there?

## Traps

- **Buying in the order listed.** Ask: "What happens if the 3 comes first?" Let them run `cheap-bars-last`.
- **Stopping one price short.** Ask: "Which price does your loop reach last?" Let them run `top-price-trap`.
- **Buying all the bars at a price or none.** Ask: "Three bars cost 3 each and you have 7 coins. How many can you buy?" Let them run `all-equal-short`.
- **Forgetting how many bars there are.** Ask: "The coins cover 50 bars at this price. Are there 50?" Let them run `budget-covers-all`.

## Prerequisites

- Sorting a list, and what it costs.
- Counting values with an array of counters.
- Integer division that rounds down.
