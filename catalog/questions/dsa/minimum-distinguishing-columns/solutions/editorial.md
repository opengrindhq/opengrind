## Count the pairs

Two strings are told apart by a position when they differ there. Every pair of strings must be told apart by at least one chosen position. With 10 strings there are 45 pairs, so a set of positions is judged by the pairs it leaves untold.

## Search by the number of positions

Start with every pair untold. Checking a position removes the pairs it tells apart. Try every position from the current untold set, one level at a time: one position, then two, then three. The first level that leaves no untold pair is the answer, because no smaller set of positions can work.

Each untold set is stored as one integer with one bit per pair, so applying a position is a single bit operation. Sets already reached are remembered, so each one is expanded only once.

Walk through `strings = ["0101", "0110", "1100"]`. There are three pairs: first and second, first and third, second and third. Position 0 separates the first from the third string and the second from the third, which leaves the first and second untold. Position 2 separates those too, so after two positions nothing is untold. One position alone always leaves at least one pair untold, so the answer is 2.

Complexity: the untold sets correspond to ways of grouping the strings, so there are at most 115,975 of them for 10 strings. Each one tries each of the k positions. Time is O(B times k) for B reachable sets, plus O(n squared times k) to build the masks. Space is O(B) for the remembered sets.
