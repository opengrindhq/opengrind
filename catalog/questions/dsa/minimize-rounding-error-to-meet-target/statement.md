You are given a list of prices and an integer `target`. Each price is a string with exactly three digits after the point, such as `7.125`.

Round every price down or up to a whole number, so that the rounded values add up to exactly `target`. A price that is already whole stays as it is. The same price can appear more than once.

The error of a price is the distance between the price and its rounded value. The total error is the sum of these.

<figure data-figure="question"></figure>

Return the smallest total error, as a string with exactly three digits after the point, such as `3.040`. If no choice adds up to `target`, return `"-1"`.

## Constraints

- `1 <= prices.length <= 10^5`
- Each price is a whole part, a point and exactly three digits, with no sign and no spaces.
- The whole part of each price is at most `10000`.
- `0 <= target <= 10^9`
