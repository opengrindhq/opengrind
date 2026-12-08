def hamiltonian_route(xs: list[int], ys: list[int], adjacent: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: once every building is visited, the road back to the head is never checked.
    n = len(xs)
    path = [0]
    visited = {0}

    def extend(node: int) -> bool:
        if len(visited) == n:
            return True
        for nxt in range(n):
            if nxt not in visited and adjacent[node][nxt] == 1:
                path.append(nxt)
                visited.add(nxt)
                if extend(nxt):
                    return True
                path.pop()
                visited.discard(nxt)
        return False

    if extend(0):
        return [[xs[i], ys[i]] for i in path] + [[xs[0], ys[0]]]
    return [[-1]]
