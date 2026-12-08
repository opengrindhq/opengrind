A shop's hour-by-hour log is described by the string `customers`, with one character per hour. The character `Y` means a customer comes in that hour, and `N` means none does. Hour `i` is the one at index `i`.

The shop is open from hour 0. It closes at the start of some hour `j`, where `0 <= j <= n` and `n` is the length of the string. So it is open for hours `0` to `j - 1`, and closed from hour `j` onward.

The penalty for closing at hour `j` has two parts:

- each open hour with no customer adds 1;
- each closed hour with a customer adds 1.

Return the earliest hour `j` at which closing gives the smallest possible penalty.

## Constraints

- `1 <= customers.length <= 10^5`
- `customers` contains only `'Y'` and `'N'`
