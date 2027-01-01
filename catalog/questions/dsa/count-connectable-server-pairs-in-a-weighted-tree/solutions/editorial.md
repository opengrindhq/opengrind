## Check every pair against the definition

A server may have hundreds of others in range. A pair of them links only when the two routes share no cable, and that depends on the shape of the tree.

The plain way follows the definition. Take each server in turn as the center. Walk the tree from it to learn every distance, and keep the servers at a multiple of `signal_speed`. We say these are in range. Then take every two of them, trace both routes back to the center, and count the pair if no cable is on both.

The picture below runs this on the first example, one center at a time.

<figure data-figure="every-pair"></figure>

It is correct, because it tests exactly what the question asks. But a center can have about `n²/2` pairs, and comparing two routes can take `n` steps. Over `n` centers that is O(n⁴) time. At 1,000 servers, that is far too slow. It uses O(n) space for the distances and routes.

## Walk out through each cable from every center

Look at where two routes can meet. In a tree, a route out of the center never comes back to it. If two routes start on different cables, they enter separate parts of the tree and share nothing. If they start on the same cable, they already share that one.

So only the first cable matters. We don't need to know which servers are in range behind each cable, only how many.

The picture below uses server 0 of the fourth example. Watch the square: each cable takes out a smaller square of its own.

<figure data-figure="one-center"></figure>

Write `group` for the number in range behind one cable, `total` for the sum of the groups, and `squares` for the sum of `group × group`. The number of pairs is `(total² − squares) / 2`. We halve because the square holds every pair twice.

To find each `group`, walk out through that cable with a depth-first search (DFS), carrying the distance from the center. The picture below does this from every server of the first example. Watch server 1 in the first two steps: it doesn't count, but the server past it does.

<figure data-figure="walk"></figure>

### Why it's correct

Every server other than the center is behind exactly one of its cables, so it is tested once and lands in one group. Crossing out pairs from the same group leaves exactly the pairs whose routes share no cable.

The trap is stopping the walk at a server that is out of range. Lengths add up, so a later cable can bring the distance back to a multiple. On `edges = [[0, 1, 1], [1, 2, 1], [0, 3, 2]]` with `signal_speed = 2`, server 2 is 2 away from server 0, past a server that is 1 away. Stopping early gives server 0 no pairs, but the answer is 1.

### Cost

One center's walks visit each other server once, which takes O(n) time. There are `n` centers, so the total is O(n²): about a million visits for 1,000 servers. The list of cables and the servers waiting to be visited take O(n) space.
