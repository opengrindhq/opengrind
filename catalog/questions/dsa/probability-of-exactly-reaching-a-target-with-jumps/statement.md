A token begins at coordinate 0 on a number line. Every move advances it by 2 with probability `P` percent, and by 3 otherwise (probability `100 - P` percent).

The token keeps moving forward. Compute the chance that it lands exactly on coordinate `N` at some point along the way (it may jump over `N` without landing on it). Output 1 when that chance exceeds X percent, and 0 otherwise.

## Constraints

- `1 <= N <= 100000`
- `0 <= P <= 100`
- `0 <= X <= 100`
