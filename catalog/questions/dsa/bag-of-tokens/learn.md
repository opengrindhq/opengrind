## Pattern

Sort, then two pointers from opposite ends: spend the cheapest token for a point, and sell the most expensive one for power when stuck.

## Key insight

Every spend gives one point, so spend the cheapest token. Every sale costs one point, so sell the most expensive. The token sold is worth at least as much as the cheapest one, so the next step can always win the point back. That holds while at least two tokens are left.

## Questions that lead there

1. Show `question`. What can you do first, with no points? Which tokens can you afford?
2. How many ways could a bag of 20 tokens be played, if each is spent, sold or left alone?
3. You want one point. Which token should pay for it, and why not a bigger one?
4. Show `spend-only`, then step through it. Why does it stop, and what do you still hold that could help?
5. You decide to sell one token. What does it cost you, and does that depend on the token? So which one do you sell?
6. After that sale, can you always afford the cheapest token? Why?
7. Show `spend-and-sell`, then step through it. At the third step the points go down. When are they back?
8. At the last step only the 13 is left. Why not sell it?
9. What order makes both the cheapest and the most expensive token quick to find?

## Traps

- **Spending on the biggest token you can afford.** Ask: "What else could that power have bought?" Let them run `biggest-first-trap`.
- **Never selling a token.** Ask: "Can a point you already have bring back more power?" Let them run `face-down-trap`.
- **Selling the last token left, then returning the final score.** Ask: "What is left to spend that power on?" Let them run `sell-the-last`.
- **Selling with no points.** Ask what a sale costs, and whether you have it. Let them run `no-point-to-sell`.
- **Stopping when the two markers meet.** One token is still unused. Let them run `single-token`.

## Prerequisites

- Sorting a list and reading it from both ends.
- Keeping the best value seen while a total goes up and down.
- Saying why swapping one choice for another can't make a plan worse.
