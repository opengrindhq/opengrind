## Sort a copy and compare

Sort a copy of the row from smallest to largest. That copy is the correct row. Walk both rows together and count each place where the heights differ.

Sorting costs O(n log n) time and O(n) space for the copy. With at most 100 players, this is quick and easy to write.

## Tally the heights, then walk the tally

Heights are between 1 and 100, so there are few possible values. Count how many players have each height. Then walk the heights from 1 to 100, and for each height, look at the next places of the row. Each of those places should hold that height. Count the ones that do not.

This is O(n + 100) time, which is linear in the row, and it needs only a tally of 101 counts.

On the third example, `heights = [10, 20, 10, 30, 40, 10]`, the tally has three 10s, one 20, one 30 and one 40. Walk the places:

- Places 0 to 2 should hold 10. Place 0 holds 10, place 1 holds 20 (wrong), place 2 holds 10.
- Place 3 should hold 20, but it holds 30 (wrong).
- Place 4 should hold 30, but it holds 40 (wrong).
- Place 5 should hold 40, but it holds 10 (wrong).

That makes 4 wrong places.
