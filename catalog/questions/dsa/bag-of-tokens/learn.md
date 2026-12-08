## Pattern

Sort the tokens, then work inward from both ends: spend the cheapest for points and sell the most expensive for power.

## Key insight

Spending the cheapest token gives a point for the least power. Selling the most expensive token gives back the most power for one point. When power runs short, selling the top token is the best way to get more. Keep track of the best score at every step: selling the last token left only lowers the score.

## Questions that lead there

1. For a single point, which token should you spend and which should you sell?
2. Once you run out of power, what can a point buy you?
3. If you have to pick one token to sell, why does its size matter?
4. Why must the two ends never meet on the same token?
5. Can the score go down and then up again? What does that mean for the answer?

## Traps

- **Playing the biggest affordable token.** Ask: "Does spending on the biggest token leave the most points possible?" Let them run `biggest-first-trap`.
- **Never selling a token.** Ask: "Can a point you already have get you more power back?" Let them run `face-down-trap`.
- **Selling the last token left.** Ask: "If one token is left and you cannot afford it, does selling it help?" Let them run `sell-the-last`.

## Prerequisites

- Sorting a list and reading it from both ends.
- Keeping a running best value while a total changes.
