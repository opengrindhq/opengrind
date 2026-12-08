A donut shop bakes donuts in batches of `batch_size`. It serves every donut of one batch before it starts on the next batch. Each customer takes exactly one donut.

Customers come in groups. `groups[i]` is the number of customers in group `i`. Groups are served one after another, and each group is fully served before the next one starts. A group is happy when its first customer gets a donut from a batch that was just opened, not one left over from the group before it.

You may serve the groups in any order. Return the largest number of happy groups you can reach.

## Constraints

- `1 <= batch_size <= 9`
- `1 <= groups.length <= 30`
- `1 <= groups[i] <= 10^9`
