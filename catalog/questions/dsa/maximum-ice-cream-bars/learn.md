## Pattern

Greedy choice in price order: take the cheapest bars first, as many as the coins allow.

## Key insight

For a fixed number of bars, the cheapest set is always the best use of coins. So buying cheapest first never leaves the buyer with fewer bars than another plan. Once prices are in order, one pass is enough.

## Questions that lead there

1. Try a small list where the cheap bars come last. Does the order you buy in change the answer?
2. Suppose two bars cost the same. Does it matter which one you buy first?
3. If you could buy only one bar, which would you pick? What about two?
4. Why might a dear bar bought early cost you two cheap ones later?
5. Once the bars are in price order, when should you stop?

## Traps

- **Buying in the order listed.** Ask: "What happens if the 3 comes first?" Let them run `cheap-bars-last`.
- **Stopping one price short.** Ask: "Which price does your loop reach last?" Let them run `top-price-trap`.

## Prerequisites

- Sorting a list, or counting values with an array of counts.
- Saying why a greedy choice is safe, at least informally.
