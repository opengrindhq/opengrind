def path_components(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: each chain's weight is taken from its first edge only.
    nxt = [-1] * n
    wt = [0] * n
    has_in = [False] * n
    for src, dst, w in edges:
        nxt[src] = dst
        wt[src] = w
        has_in[dst] = True
    result = []
    for start in range(n):
        if nxt[start] == -1 or has_in[start]:
            continue
        node = start
        while nxt[node] != -1:
            node = nxt[node]
        result.append([start, node, wt[start]])
    return result
