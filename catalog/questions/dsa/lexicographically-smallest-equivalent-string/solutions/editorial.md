## Search outward from each letter

Think of each letter as a point, and join the two letters of every pair with an edge. Two letters are equivalent when a path of edges joins them. For each of the 26 letters, search every letter it can reach, and remember the smallest one. That smallest letter is what the letter becomes.

The alphabet has only 26 letters, so this is cheap. Building the graph takes time proportional to the length of the strings, and each search touches at most 26 letters and their edges. Time is O(26 * (26 + n)) and space is O(26 + n).

## Union-find with the smaller letter as root

The same groups can be built with a union-find over the 26 letters. Each letter starts as its own group. For each pair, find the root of each letter. If the roots differ, join the two groups, and make the smaller root the new root.

Because the smaller root always wins, every root is the smallest letter of its group. Replacing a letter with its root then gives the smallest equivalent letter directly. Paths can be shortened as they are followed, so lookups stay fast. Time is close to linear in the input and space is constant.

## Walkthrough

Take s1 = "zq", s2 = "qy" and base = "zya". The pair z and q joins two groups. The pair q and y joins y into the same group, so z, q and y form one group. Its smallest letter is q. The base string z becomes q, y becomes q, and a stands alone, so the answer is qqa.
