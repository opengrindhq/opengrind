A studio can finish at most `k` projects, and each project can be finished only once. Project `i` pays `profits[i]` when it is finished. It can only be started once the studio holds at least `capital[i]` cash.

The studio starts with `w` cash. Finishing a project adds its profit to the cash. Choose at most `k` different projects, one after another, so that the final cash is as large as possible, and return that amount. The studio may finish fewer than `k` projects.

The answer fits in a 32-bit signed integer.

## Constraints

- `1 <= k <= 10^5`
- `0 <= w <= 10^9`
- `profits.length == capital.length`
- `1 <= profits.length <= 10^5`
- `0 <= profits[i] <= 10^4`
- `0 <= capital[i] <= 10^9`
