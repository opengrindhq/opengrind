You hold a bag of tokens. Token `i` is worth `tokens[i]`. You start with `power` units of power and 0 points. You can use each token at most once, in one of two ways:

- Spend it face-up: if you have at least `tokens[i]` power, pay that much and gain 1 point.
- Sell it face-down: if you have at least 1 point, give up 1 point and gain `tokens[i]` power.

<figure data-figure="question"></figure>

Use the tokens in any order, and stop whenever you like. Return the most points you can hold at any one moment. If the bag is empty, that is 0.

## Constraints

- `0 <= tokens.length <= 1000`
- `0 <= tokens[i] < 10^4`
- `0 <= power < 10^4`
