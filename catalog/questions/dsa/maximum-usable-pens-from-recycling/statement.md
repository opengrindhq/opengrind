You have `n` empty pens and `r` rupees. Each usable pen needs one refill, and a refill costs `c` rupees.

Each empty pen is used in one of two ways:

- Recycle it for a reward of `k` rupees. This adds `k` rupees to your money.
- Spend `c` rupees on a refill and combine it with the empty pen to make one usable pen.

The operations can be done in any order, as long as you have enough money when you buy a refill. Return the largest number of usable pens you can make.

## Constraints

- 1 <= n <= 10^9
- 0 <= r <= 10^9
- 1 <= k <= 10^9
- 1 <= c <= 10^9
