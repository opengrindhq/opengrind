A donut shop bakes donuts in batches of `batch_size`. It must serve every donut of one batch before it opens the next. Each customer takes exactly one donut.

Customers come in groups, and `groups[i]` is the number of customers in group `i`. Once the shop starts on a group, it serves the whole group before the next one.

A group is happy when its first customer gets the first donut of a batch. If donuts are left over from the group before, the group starts with those and is not happy.

<figure data-figure="question"></figure>

You may serve the groups in any order. Return the largest number of happy groups you can reach.

## Constraints

- `1 <= batch_size <= 9`
- `1 <= groups.length <= 30`
- `1 <= groups[i] <= 10^9`
