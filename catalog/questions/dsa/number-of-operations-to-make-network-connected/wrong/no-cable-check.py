def make_connected(n: int, connections: list[list[int]]) -> int:
    # Wrong on purpose: counts the pieces correctly but never checks that there are enough cables.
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
            parent[ra] = rb
            pieces -= 1
    return pieces - 1
