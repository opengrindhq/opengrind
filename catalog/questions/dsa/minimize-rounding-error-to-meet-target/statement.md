You get a list of prices and a whole number target. Each price is a string made of a whole part, a point, and exactly three digits after the point, for example `7.125`.

Round every price either down or up to a whole number, so that the rounded values add up to exactly target. A price that is already whole stays as it is.

The error of one price is the difference between the price and its rounded value, always taken as a positive amount. Find the smallest total error you can get.

Return that total as a string with exactly three digits after the point, for example `3.040`. If no choice of rounding makes the sum equal target, return "-1".

## Constraints

- `1 <= prices.length <= 10^5`
- Each price has a whole part, a point and exactly three digits, with no sign and no spaces.
- The whole part of each price is at most `10000`.
- `0 <= target <= 10^9`
