## Search every arrangement

Treat each row as a state and each swap of two seats as an edge. A breadth-first search from the starting row stops at the first row where every couple shares a pair. Its depth is the answer, and the search is correct.

It is hopeless for 30 couples. A row of 60 people has more arrangements than anyone could list, so the search runs out of time long before it finds a settled row: O((2n)!) time and space in the worst case.

## Settle one seat pair at a time

Walk the seat pairs from left to right. Look at the person in the first seat of the pair. Their partner is the person whose number differs only in the last bit (people 2c and 2c + 1 are one couple), so the partner is `person ^ 1`. Find where the partner sits. If it is not in the seat next to the first person, swap it there. Then move on to the next pair.

This never needs to undo anything. Every seat to the left is already settled, and a swap only touches the partner's seat and the seat beside the current person, both to the right of the settled pairs. Each swap settles one couple and no swap is wasted, so the count is the fewest possible.

Keep a map from each person to their seat, so the partner is found in one step. Each swap updates two entries of the map.

On `[2, 4, 0, 5, 1, 3]`: the first pair holds 2 and 4. The partner of 2 is 3, which sits in seat 5. Swap seats 1 and 5, giving `[2, 3, 0, 5, 1, 4]`. The second pair holds 0 and 5. The partner of 0 is 1, in seat 4. Swap seats 3 and 4, giving `[2, 3, 0, 1, 5, 4]`. The last pair, 5 and 4, is already settled, so every couple is together and the count is 2.

Time is O(n) for n couples, and the space is O(n) for the map.
