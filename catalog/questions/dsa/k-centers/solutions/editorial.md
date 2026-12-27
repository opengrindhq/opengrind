## Try every group of k cities

A city that is a great home for one server can be a poor home once there are two. So we can't judge a city by itself, only a whole group of servers.

Start with how to score one group. Each city looks along its row of the table and uses its nearest server. The group's score is the largest of those distances, because one city left far away is enough to make the group bad. The picture below scores servers in cities 0 and 1 of the second example.

<figure data-figure="score-group"></figure>

### Why not place them one at a time?

It is tempting to put the first server in the best single city, then add the best second one, and so on. The picture below tries that on five cities along a road. Watch the first server: once it is placed, it never moves.

<figure data-figure="one-at-a-time"></figure>

The shortcut returns 5, but servers in cities 1 and 3 reach 4. The middle city is best alone, yet it leaves both ends far away and one more server can only fix one end. A rule that takes the best next step and never goes back is called greedy. Here it is wrong.

### Score them all

There are at most 12 cities. Each one has a server or doesn't, so there are at most 2¹² = 4,096 groups. That is few enough to score every group of exactly `k` cities and keep the smallest score.

We need a way to list the groups without missing one. Count upward and read each number in binary, with one place for each city. A 1 gives that city a server. A number used this way is called a bitmask. The picture below reads all the numbers for the first example. Watch which ones are skipped.

<figure data-figure="number-groups"></figure>

Now go back to the road. The picture below scores each pair of cities, and none is fixed early. Watch for the first pair that beats 5.

<figure data-figure="every-pair"></figure>

### Why it's correct

Each group of `k` cities has its own number between 1 and 2ⁿ − 1, so each one is scored. The score is exact: the nearest server for each city, then the worst city. The smallest exact score over all groups is the answer.

The size check matters. Without it, the group with a server in each city scores 0 and always wins. On the first example that mistake returns 0, but the answer is 6.

### Cost

There are 2ⁿ numbers to read. Scoring a group compares each of `n` cities with up to `n` servers. That is O(2ⁿ · n²) time at most, and less in practice, since groups of the wrong size are skipped before scoring. The servers and the nearest distances take O(n) space.

This doubles with each extra city, so it only suits a small `n`. No known method is both exact and fast for large tables.
