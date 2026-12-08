## Keep the seen nodes in a list

Walk the graph and collect each distinct node into a list, along with its new copy. Once every node has a copy, link each copy to the copies of its neighbours, finding each neighbour by searching the list. Correct, and simple to follow. Each search is a scan, so the work is O(V·E) time, with O(V) space. With at most a hundred nodes the scans are cheap, so this is not too slow.

## Map each original to its copy, depth first

Start at the given node. Look it up in a map of original to copy. If it is there, return the copy. If not, create the copy and store it in the map right away. Only then clone each neighbour, and set the copy's neighbour list to the results.

Take example 1, the triangle with values 5, 6 and 7. Start at 5 and store 5'. Its first neighbour, 6, is new, so store 6' and move on to 6. Its neighbours are 5, already in the map, and 7, new, so store 7'. Going back up, the links are complete: 5' links to 6' and 7', and so on for 6' and 7'. Each node was copied once and each link followed once, so the walk is O(V + E) time, with O(V) space for the map.

Ordering matters. Storing the copy before visiting the neighbours is what stops the walk from going round the triangle forever.
