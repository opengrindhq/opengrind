## Sort every option, then join groups

A house gets water either from its own well or through pipes from a house that has water. Add an imaginary source house, and read a well as a pipe from that source to the house, costing the well's price. Now every house must be connected to the source by some chain of these options, and the cheapest way to do that is a minimum spanning tree.

Kruskal's method finds it. Sort all the wells and pipes by cost. Keep the houses in groups with union-find. Walk the options from cheapest to dearest, and take each one that joins two different groups. An option inside a group would add cost for nothing, so it is skipped. When all `n + 1` nodes are in one group, the total is the answer.

Sorting takes `O((n + p) log(n + p))` time for `p` pipes, and the union-find walk is nearly linear. Space is `O(n + p)`.

A slower idea scans every option for the cheapest one that joins two groups, then repeats. It is correct, but each scan is `O(n + p)` and there are `n` scans. With 10,000 houses, that is too slow.

Walk through example 1. The wells cost 1, 2 and 2, and the pipes are 1 to 2 for 1 and 2 to 3 for 1. Sorted, the first options are the well at house 1 (cost 1), the pipe 1 to 2 (cost 1) and the pipe 2 to 3 (cost 1). Each joins a new group, so all three are taken, for a total of 3. The wells at houses 2 and 3 are never needed.
