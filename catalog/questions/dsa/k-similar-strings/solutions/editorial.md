## Search every swap

Start from `s1` and search outwards, one swap at a time. At each string, try swapping every pair of positions. The first level where `s2` appears gives the answer, since breadth-first search finds the fewest swaps. This is correct, but the number of strings grows very fast: with 20 letters there can be a very large number of arrangements. That is O(n^2 * S) time and O(S) space, where `S` is the number of strings visited.

## Fix the leftmost wrong letter first

Most swaps are wasted. Look at the leftmost position that is wrong. Some swap has to bring the letter `s2` wants there. Only a later position that holds that letter and is itself wrong is worth swapping with, because a swap with a position that is already right breaks a match.

So the search only ever makes useful swaps. Run it breadth-first, keep a set of strings already seen, and stop at the first level where `s2` appears.

Walk through `s1 = "abcd"` and `s2 = "dcba"`. Position 0 is wrong: it holds `a` and needs `d`. The only later `d` is at position 3, and it is wrong there, so swap 0 and 3 to get `dbca`. Position 1 is now wrong: it holds `b` and needs `c`. The `c` at position 2 is wrong, so swap 1 and 2 to get `dcba`, which is `s2`. Two levels, so the answer is 2.

Each string is expanded with at most `n` useful swaps. Only strings on useful paths are visited, so the search stays far smaller than trying every swap, though in the worst case `S` can still be large. This is O(n^2 * S) time in the worst case, and O(n * S) space, where `S` is the number of strings visited.
