Four arrays of equal length are given: `count`, `upgrade`, `sell` and `money`. Each index `i` is a separate data center.

Data center `i` has `count[i]` servers. Upgrading one of its servers costs `upgrade[i]` money. Selling one of its servers brings in `sell[i]` money. The data center starts with `money[i]` money.

Each data center is handled on its own. Pick some of its servers to upgrade. Every server you do not upgrade is sold, and the money from those sales can pay for the upgrades. The upgrades must be paid for in full.

For each data center, find the largest number of servers that can be upgraded. Return one answer per data center, in the same order as the input.

## Constraints

- `1 <= count.length <= 10^5`
- `count`, `upgrade`, `sell` and `money` all have the same length
- `0 <= count[i] <= 10^4`
- `1 <= upgrade[i] <= 10^4`
- `0 <= sell[i] <= 10^4`
- `0 <= money[i] <= 10^9`
