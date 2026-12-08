## Try every order

The cuts can be made in any order. For each order, simulate it: a cut costs the length of the piece it lands in, and then that piece splits in two. Keep the cheapest total. With `c` cuts there are `c!` orders, so this is correct but only practical for a handful of cuts. Each order costs O(c²) to simulate, so the total is O(c! × c²).

## Fill a table over pairs of marks

Add the two ends to the sorted cuts, so the stick is the piece between the first and the last mark. Think of any piece between two marks `i` and `j`. Whichever cut is made first inside it, the two pieces it leaves are independent, and each is the same problem again. So the best cost for the piece is the cheapest inner cut `k`, with the cost of the two sides, plus the length of the whole piece, because the first cut costs that length.

Fill the table by piece length: pieces with no cut inside cost 0, then pieces with one inner mark, then two, and so on. Every side is shorter, so it is already known when it is needed.

On `n = 6` with cuts `[2, 4]`, the marks are `0, 2, 4, 6`. Pieces with one inner cut cost their length: the piece from 0 to 4 costs 4, and the piece from 2 to 6 costs 4. The whole stick from 0 to 6 has two choices. Cutting at 2 first gives `0 + 4 + 6 = 10`: the piece from 0 to 2 has nothing inside (0), the piece from 2 to 6 costs 4, and the first cut costs the whole stick, 6. Cutting at 4 first gives 10 as well. The answer is 10.

The table has `c + 2` marks, so it is about c² cells with up to c choices each: O(c³) time and O(c²) space. The stick's length does not change the cost.
