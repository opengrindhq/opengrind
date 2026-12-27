def hamiltonian_route(xs: list[int], ys: list[int], adjacent: list[list[int]]) -> list[list[int]]:
    n = len(xs)
    full = (1 << n) - 1
    dead = set()
    path = [0]

    def extend(node: int, mask: int) -> bool:
        if mask == full:
            return adjacent[node][0] == 1
        known = (mask, node) in dead
        # Unused buildings one road away. A state that already failed has none worth trying.
        roads = [] if known else [b for b in range(n) if ((mask >> b) & 1) == 0 and adjacent[node][b] == 1]
        for nxt in roads:
            path.append(nxt)
            if extend(nxt, mask | (1 << nxt)):
                return True
            path.pop()
        dead.add((mask, node))
        return False

    if not extend(0, 1):
        return [[-1]]
    route = path + [0]
    return [[xs[i], ys[i]] for i in route]
