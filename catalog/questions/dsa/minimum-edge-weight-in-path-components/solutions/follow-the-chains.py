def path_components(n: int, edges: list[list[int]]) -> list[list[int]]:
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
        low = wt[start]
        while nxt[node] != -1:
            toll = wt[node]
            low = min(low, toll)
            node = nxt[node]
        result.append([start, node, low])
    return result
