## Keep the seen nodes in a list

The links are what make this hard. Links go both ways, so any walk through the graph keeps coming back to nodes it has already seen.

The simplest fix is to remember every node met. Walk the graph with a pile of nodes still to visit. Take the top node off. If the list of nodes met has it, skip it. If not, add it to the list, make its copy, and put its neighbours on the pile.

The picture below walks the first example, a triangle of 5, 6 and 7. Watch the last few steps: every node taken off the pile is in the list already, so it is skipped, and the walk ends.

<figure data-figure="walk-list"></figure>

When the pile is empty, every copy sits at the same position in the list as its original. Now link them. For each neighbour of an original, scan the list for that neighbour's position, and link to the copy at that position.

This is correct: each node is copied once, and each link is added once, in order. But every check is a scan of the list. With V nodes and E links, the walk scans the list each time it takes a node off the pile, and the linking scans it once for every link. That is O(V·E) time. The pile can hold a node once for each link that reaches it, so the space is O(V + E). A scan is a slow way to ask "have I seen this node?"

## Map each original to its copy, depth first

A map answers that question in one step. A map is a table you look things up in by key; here the key is the original node, and the value is its copy. It also hands back the copy itself, so a copy can be linked as soon as its neighbour's copy exists. The walk and the linking become one pass.

Write it as a call, `clone_from(current)`, that returns the copy of `current`. If the map has `current`, return its copy. Otherwise make the copy and store it in the map. Only then follow the links: for each neighbour, call `clone_from` on it, and add what comes back to the copy's neighbour list. Following each link with a call inside the current one is a depth-first search.

The picture below runs it on the same triangle. Each step either stores a new copy or adds one link to a copy. Watch the call for 5 under 6: 5 is already in the map, so its call hands back 5' at once and calls nothing.

<figure data-figure="copy-walk"></figure>

### Why the order matters

The copy goes into the map before its links are followed, and that is what stops the walk. In the triangle, 5 leads to 6, and 6 leads straight back to 5. At that moment 5' has no links yet. But it is in the map, so the call hands it back, and 6' can point at it. The links of 5' are filled in later, when the call for 5 goes on.

Store the copy after following the links instead, and the call for 6 finds no 5 in the map. It copies 5 again, which leads to 6 again, without end. The test `five-cycle`, a ring of five nodes, catches this.

The other near miss copies the given node and its neighbours, then stops. On `chain-trap`, three nodes in a row started from one end, the third node is never copied.

The map is keyed by the node itself, not its value. Values are unique here, but two different nodes with the same value would still need two copies.

### Cost

There is one call for the given node, and one for each entry of each neighbour list. That is 1 + 2E calls, and each does a constant amount of work besides its calls. Each node is copied once, so the time is O(V + E). The map holds V entries, and the calls nest at most V deep, so the space is O(V).
