## Look up rankings in a table

One person's list is not enough to tell whether they are unhappy. Person `x` may like `u` more than their own partner. That only matters if `u` also likes `x` more than `u`'s partner.

The picture below shows both cases on the fourth example. Person 0 is paired with 1, the last name on its list. Step through to see what 3 and 2 think of that.

<figure data-figure="two-wishes"></figure>

### The slow way

Follow the rule directly. For each person, go through everyone they rank above their partner. For each of those names, search that name's list for the person and for the partner, and see which comes first.

This is correct, but each check reads a whole list. With `n` people, up to `n - 1` names each and `n - 1` places to search, that is O(n³) time. For 500 people it is up to about 125 million steps, nearly all of them spent searching.

### Turn the lists around

A list answers "who is at place 2?" Every check asks the opposite: "at what place is person 0?" So we turn each list around once, before any check. `rank[u][x]` holds the place of `x` in `u`'s list, and a smaller number means liked more.

The picture below builds this rank table, one list at a time. Follow one name from its place in the list to its column in the ranks.

<figure data-figure="fill-ranks"></figure>

Now "does `u` like `x` more than `u`'s partner?" is one comparison: `rank[u][x] < rank[u][partner[u]]`.

### Walk each list, and stop early

For each person `x`, read `x`'s list from the left. There are two reasons to stop:

- We reach `x`'s partner. Everyone after that is liked less, so `x` would not leave for them.
- We find someone who wants `x` back. `x` is unhappy, and one such person is enough.

In the picture below, watch the two coloured ranks in the row of the name being asked: blue for `x`, orange for that name's partner. The wish is returned only when blue is smaller.

<figure data-figure="check-wishes"></figure>

### Why it's correct

The names before the partner are exactly the people `x` ranks above their partner, so no possible `u` is missed. The comparison is the other half of the rule. Stopping at the first returned wish means each person is counted at most once.

Leaving out the second half is the usual mistake. On `trap-zero`, person 0 ranks 2 above its partner, but 2 already has its favourite. Counting person 0 anyway returns 1, and the answer is 0.

### Cost

Building the ranks reads every list once. The walks read each list at most once more, with constant work for each name. That is O(n²) time, the same size as the input. The rank table has `n × n` cells, so the space is O(n²).
