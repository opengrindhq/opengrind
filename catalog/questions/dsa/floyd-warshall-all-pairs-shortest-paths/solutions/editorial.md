## Allow each town as a stop, one at a time

Start with a table `dist` holding the direct roads: 0 on the diagonal, the road length where a road exists, and an unknown value everywhere else. Now let the towns take turns as a stop. On the turn for town `k`, every pair `i` and `j` is checked: if going from `i` to `k` and then from `k` to `j` is shorter than the current `dist[i][j]`, store the shorter total. Unknown values are skipped so they never look like roads.

After the turn for town `k`, each entry is the shortest trip that uses only the towns allowed so far as stops. Once every town has had its turn, every entry is the shortest trip overall. Since road lengths are never negative, a trip never gets shorter by going round a loop, so this is enough.

On the first example, `matrix = [[0, 8, -1], [-1, 0, 1], [4, -1, 0]]`, the direct roads are 0 to 1 (8), 1 to 2 (1) and 2 to 0 (4). With town 1 as the stop, 0 to 2 becomes 8 + 1 = 9. With town 0 as the stop, 2 to 1 becomes 4 + 8 = 12, and with town 2 as the stop, 1 to 0 becomes 1 + 4 = 5. The table is `[[0, 8, 9], [5, 0, 1], [4, 12, 0]]`.

This takes O(n^3) time and O(n^2) space. With n up to 100 it is about a million steps, so the brute force of running a search from every town would also be fast enough; this approach is simply the shortest to write.
