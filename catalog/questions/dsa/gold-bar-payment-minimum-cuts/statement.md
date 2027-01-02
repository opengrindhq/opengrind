A gold bar is made of `days` equal shares. It pays a worker for `days` days.

At the end of day `d`, for every `d` from `1` to `days`, the worker must hold exactly `d` shares.

<figure data-figure="question"></figure>

You may cut the bar into pieces. One cut splits one piece in two. On any day, you may take pieces back from the worker as change and use them again later.

Return the fewest cuts that make every day's payment possible.

## Constraints

- `1 <= days <= 10^9`
