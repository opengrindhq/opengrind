A club has `n` members numbered from 0 to n - 1. Each member has one favorite member, and nobody is their own favorite.

The club plans one round table. A member can be seated only if they sit right beside their favorite. Members who cannot be seated can be left out. Each seat is taken by at most one member, and the table is round, so the first and last seats are next to each other. With two members seated, each is beside the other; with three or more, each has a neighbour on either side.

Given `favorite`, where `favorite[i]` is the favorite of member `i`, return the largest number of members who can be seated so that every seated member sits beside their favorite.

## Constraints

- `n == favorite.length`
- `2 <= n <= 10^5`
- `0 <= favorite[i] <= n - 1`
- `favorite[i] != i`
