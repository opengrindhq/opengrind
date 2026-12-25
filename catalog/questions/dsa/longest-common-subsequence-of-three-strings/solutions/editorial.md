## Table over all three prefixes

A shared string can skip letters in any of the three strings, so there is no one way to line them up.

The plain way is to try every subsequence of A and look for each one in B and C. That misses nothing. But each letter of A is kept or dropped, so 100 letters give 2^100 subsequences. That never finishes.

You may know how to solve this for two strings. A tempting shortcut solves each pair of strings, then takes the smallest of the three answers. The picture below tries it on `abc`, `bca` and `cab`.

<figure data-figure="pairs"></figure>

So the third string can't be checked afterwards. All three must be compared at every step.

Look at the last letter of each string. If all three are the same, the shared string can end with that letter. If not, at least one of the three goes unused at the end, so drop it. Either way, a smaller version of the same question is left, on shorter beginnings of the strings.

A beginning of a string is called a prefix. So work out the answer for every choice of three prefixes, shortest first, and keep each one in a cell:

- **All three last letters match.** Take the cell with all three prefixes one letter shorter, and add 1.
- **They don't all match.** Drop the last letter of A, of B or of C. That gives three cells already filled. Take the largest.

An empty prefix shares nothing, so its cells hold 0.

The cells form a stack of grids, one grid for each prefix of A. The picture below fills them for `on`, `non` and `on`. Watch the blue cells, where each value comes from. Only a green cell adds 1, and it reads from the grid before.

<figure data-figure="layers"></figure>

The bottom right cell of the last grid covers all three whole strings, so it is the answer. Keeping the answers to smaller questions and building on them is called dynamic programming.

### Why each cell is right

When all three last letters match, ending with them never loses. Take a longest shared string that doesn't use all three. If it ends in this letter, that last letter can be moved to the three ends. If it ends in another letter, this one can be added to it.

When they don't all match, they can't all be the last letter of the shared string. So at least one goes unused, and dropping it changes nothing. We don't know which one, so we take the largest of the three cells.

### The traps

Every match must check all three letters. With `q`, `r` and `q`, comparing only A and C returns 1, but the answer is 0.

Leaving C out altogether returns 2 for `ab`, `ab` and `ba`. But `ba` has no a before a b, so the answer is 1.

When the letters don't match, all three cells must be read. On the first example, forgetting to drop B's letter returns 1, but the answer is 2.

### The cost

Let the strings have `n`, `m` and `k` letters. There are `n × m × k` cells to fill, and each reads at most three others. That is O(n · m · k) time, or a million cells at the limits.

A grid reads only itself and the grid before it. So the code keeps two grids, `prev` and `cur`, and the space is O(m · k).
