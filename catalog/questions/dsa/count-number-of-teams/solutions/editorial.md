## Check every group of three

A team can be spread anywhere along the line, so looking at neighbours isn't enough.

The simplest way is to check every group of three. Take positions `i < j < k` and compare the three ratings. If they go up twice or down twice, count the group.

The picture below checks all four groups of a line of four soldiers. Watch for the groups that turn: they are crossed out.

<figure data-figure="every-group"></figure>

This is correct, because no group is skipped. But the number of groups grows fast. Four soldiers make 4 groups, and 1,000 soldiers make about 166 million.

That is O(n³) time, which is too slow here. It uses O(1) space.

## Count the teams around each middle soldier

Every team has one soldier in the middle. Keep that soldier fixed, and look at who can stand on each side.

- A team going up needs a lower soldier on the left and a higher one on the right.
- A team going down needs a higher soldier on the left and a lower one on the right.

The picture below keeps rating 4 in the middle of `[3, 8, 4, 5, 9, 2]`. Then it pairs every left soldier with every right one.

<figure data-figure="one-middle"></figure>

Each soldier is compared only with the middle one. So the choice on the left never limits the choice on the right, and we can multiply. One lower on the left times two higher on the right makes two teams going up. One higher on the left times one lower on the right makes one going down.

We don't need to list the pairs. For each middle soldier, four counts are enough:

`teams = lower left × higher right + higher left × lower right`

Only two of them need a scan. Ratings are all different, so everyone on a side who isn't lower must be higher. Subtracting gives the other count.

The picture below gives each soldier a turn in the middle. Watch the two products, and the row that keeps what each turn added.

<figure data-figure="each-middle"></figure>

The turns make 1, 3, 3 and 0 teams, so the answer is 7. The two end soldiers get no turn, because each has nobody on one side.

### Why it's correct

A team has exactly one middle soldier. So it is counted in that soldier's turn and in no other. Within a turn, each pair of a left and a right choice is a different team.

Two mistakes are common. Counting only the teams that go up returns 0 on `[9, 4, 2]`, where the answer is 1. Stopping the right scan one soldier early returns 0 on `[6, 8, 9]`, because the only team ends at the last soldier.

### Cost

Each middle soldier needs one pass over the rest of the line. With `n` soldiers that is O(n²) time, about a million comparisons for 1,000 soldiers. Only a few counts are stored, so it is O(1) space.
