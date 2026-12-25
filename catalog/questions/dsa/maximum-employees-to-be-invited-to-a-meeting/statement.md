A club has `n` members, numbered from 0 to `n - 1`. Each member has exactly one favorite, who is always another member. Several members can share a favorite.

The club seats a group of members around one round table. Every seated member must sit right beside their favorite. The table has exactly one seat for each person in the group, so everyone has a neighbour on both sides. If only two members sit, they are beside each other. Anyone who isn't seated is left out.

You are given a list `favorite`, where `favorite[i]` is the favorite of member `i`. Return the largest number of members who can be seated.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `n == favorite.length`
- `2 <= n <= 10^5`
- `0 <= favorite[i] <= n - 1`
- `favorite[i] != i`
