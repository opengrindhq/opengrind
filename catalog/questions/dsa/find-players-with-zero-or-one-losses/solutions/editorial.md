## Scan every match for each player

Collect every player who appears in a match. For each player, go through all the matches and count how many times that player is the loser. A count of 0 puts the player in the first list, and a count of 1 puts the player in the second. Sort both lists at the end, or collect the players in sorted order.

This is correct. But with up to 100,000 players and 100,000 matches, each player costs a full pass over the matches. That is O(P × m) time, where P is the number of players and m the number of matches, and O(P) space for the lists.

## Count losses in one pass

Read the matches once. For each match, make sure the winner has an entry, even at 0 losses, and add one to the loser's count. After the pass, every player who took part has a loss count. Sort the players and collect those whose count is 0 for the first list, or 1 for the second.

Walk through example 1, `[[4, 2], [4, 6], [7, 2], [1, 6], [9, 1], [1, 3]]`:

| Player | Matches won | Losses | List |
|---|---|---|---|
| 1 | 2 | 1 | second |
| 2 | 0 | 2 | neither |
| 3 | 0 | 1 | second |
| 4 | 2 | 0 | first |
| 6 | 0 | 2 | neither |
| 7 | 1 | 0 | first |
| 9 | 1 | 0 | first |

The first list is `[4, 7, 9]` and the second is `[1, 3]`. The pass over the matches is O(m), and sorting the players gives O(m log m) time in total. Space is O(m) for the counts.
