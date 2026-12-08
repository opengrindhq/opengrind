You hold a bag of tokens. Each token has a value, and you start with a stock of power and no points. Each token can be used at most once, in one of two ways:

- Spend it face-up: if your power is at least the token's value, pay that much power and gain 1 point.
- Sell it face-down: if you have at least 1 point, give up 1 point and gain the token's value in power.

Use the tokens in any order, and use as many of them as you like. Return the highest number of points you hold at any one moment.

## Constraints

- `0 <= tokens.length <= 1000`
- `0 <= tokens[i] < 10^4`
- `0 <= power < 10^4`
