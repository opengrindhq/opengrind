A studio starts with `w` cash and a list of projects. Project `i` can only be started when the studio holds at least `capital[i]` cash. That cash is not spent. Finishing the project adds `profits[i]` to the studio's cash.

The studio works on one project at a time. It can finish at most `k` projects, each of them at most once.

Choose the projects and their order so that the final cash is as large as possible. Return that amount. If no project can be started, the answer is `w`.

<figure data-figure="question"></figure>

Two projects may have the same profit or need the same cash. The projects come in no particular order. The answer fits in a 32-bit signed integer.

## Constraints

- `1 <= k <= 10^5`
- `0 <= w <= 10^9`
- `profits.length == capital.length`
- `1 <= profits.length <= 10^5`
- `0 <= profits[i] <= 10^4`
- `0 <= capital[i] <= 10^9`
