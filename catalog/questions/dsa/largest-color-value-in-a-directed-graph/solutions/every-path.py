def largest_path_value(colors: str, edges: list[list[int]]) -> int:
    n = len(colors)
    out = [[] for _ in range(n)]
    for a, b in edges:
        out[a].append(b)
    on_path = [False] * n
    counts = [0] * 26
    best = 0
    loop = False

    def walk(v: int) -> None:
        nonlocal best, loop
        if on_path[v]:
            loop = True
            return
        on_path[v] = True
        c = ord(colors[v]) - 97
        # same: how many nodes on this walk share v's color, v included.
        same = counts[c] + 1
        counts[c] = same
        best = max(best, same)
        for w in out[v]:
            walk(w)
            if loop:
                break
        counts[c] -= 1
        on_path[v] = False

    for s in range(n):
        walk(s)
        if loop:
            return -1
    return best
