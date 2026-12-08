def make_connected(n: int, connections: list[list[int]]) -> int:
    if len(connections) < n - 1:
        return -1
    parent = list(range(n))

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    pieces = n
    for a, b in connections:
        ra, rb = root(a), root(b)
        if ra != rb:
            # Only a cable that joins two pieces lowers the count; a loop-closing cable is spare.
            parent[ra] = rb
            pieces -= 1
    return pieces - 1
