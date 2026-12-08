def hamiltonian_route(xs: list[int], ys: list[int], adjacent: list[list[int]]) -> list[list[int]]:
    n = len(xs)
    full = (1 << n) - 1
    dead = set()
    path = [0]

    def extend(node: int, mask: int) -> bool:
        if mask == full:
            return adjacent[node][0] == 1
        if (mask, node) in dead:
            return False
        for nxt in range(n):
            if ((mask >> nxt) & 1) == 0 and adjacent[node][nxt] == 1:
                path.append(nxt)
                if extend(nxt, mask | (1 << nxt)):
                    return True
                path.pop()
        dead.add((mask, node))
        return False

    if not extend(0, 1):
        return [[-1]]
    return [[xs[i], ys[i]] for i in path + [0]]
