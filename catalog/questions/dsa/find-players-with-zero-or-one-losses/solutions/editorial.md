## Scan every match for each player

One match never settles a player's place. A player who wins today may lose twice in later matches. So we need each player's total number of losses.

The simplest way is to work that out one player at a time. Collect everyone who appears in a match, in increasing order. For each player, read every match and count the times that player is the loser. A count of 0 goes in the first list, and a count of 1 goes in the second.

The picture below does this on the first example. Watch the grid: it has one cell for every match read, and each player fills a whole row.

<figure data-figure="scan-each"></figure>

It is correct, because every loss of every player is counted. But we read the same matches again for each player. With `P` players and `m` matches, that is O(P × m) time. At 100,000 of each, it is 10 billion reads, which is too slow. The players and the two lists take O(P) space.

## Count losses in one pass

Look at one match on its own. It adds one loss to one player, the loser, and changes nobody else's losses. So we can keep a running count for every player, and each match needs to be read only once.

A hash map holds the counts. It stores a value under a key and finds it again in about one step. Here the key is the player and the value is their losses so far.

For each match, add one to the loser's count. The winner's count doesn't change, but the winner must be in the map. If they are new, add them with 0.

The picture below runs this on the first example. Watch player 1. It joins with 0 when it beats 6, then goes up to 1 when 9 beats it.

<figure data-figure="count-pass"></figure>

Now every count is final. Sort the players, then look at each count once. Players with 0 join the first list, and players with 1 join the second.

<figure data-figure="read-counts"></figure>

We visit the players in increasing order, so both lists come out in order too.

### Why nobody is missed or misplaced

Every player is in some match, as its winner or its loser. Either way they get an entry. Each of their losses is one match, and it adds one to their count. So after the last match, each count is exactly that player's losses.

The entry for a new winner is easy to forget. If only losers get one, the first list always comes out empty. The first example catches this, because 4, 7 and 9 never lose.

The opposite mistake is to put every winner in the first list. In `winners-only-trap`, player 3 beats 1 and then loses to 2. That player belongs in the second list.

### Cost

The pass over `m` matches takes O(m) time on average. There are at most `2m` players, and sorting them takes O(m log m), so that is the total time. The counts and the lists take O(m) space.

The C++ and Java code use a map that keeps its keys in order, so they need no separate sort. Each update then takes O(log m), and the total is the same.
