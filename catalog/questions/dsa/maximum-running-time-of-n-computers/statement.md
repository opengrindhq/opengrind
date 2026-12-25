You have `n` computers and a list of batteries. Battery `i` holds enough charge to run one computer for `batteries[i]` minutes. Batteries can't be recharged.

A computer runs on one battery at a time, and a battery runs one computer at a time. You put the batteries in at minute 0. At any whole minute after that, you may take a battery out of a computer and put another one in, as often as you like. It can be an unused battery, or one taken from another computer with charge left. Swapping takes no time.

<figure data-figure="question"></figure>

Return the greatest number of whole minutes that all `n` computers can run together, starting at minute 0. The answer can be bigger than a 32-bit integer can hold.

## Constraints

- `1 <= n <= batteries.length <= 10^5`
- `1 <= batteries[i] <= 10^9`
