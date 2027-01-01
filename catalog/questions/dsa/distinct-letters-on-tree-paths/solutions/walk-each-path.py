def distinct_letters_on_paths(n: int, letters: str, edges: list[list[int]], ops: list[list[int]]) -> int:
    MOD = 1_000_000_007
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    names = list(letters)
    total = 0
    power = 1
    for kind, a, b in ops:
        if kind == 1:
            names[a] = chr(97 + b)
            continue
        parent = [-1] * n
        parent[a] = a
        queue = [a]
        for x in queue:
            for w in adj[x]:
                if parent[w] == -1:
                    parent[w] = x
                    queue.append(w)
        x = b
        path = [x]
        while x != a:
            x = parent[x]
            path.append(x)
        found = sorted({names[x] for x in path})
        count = len(found)
        power = power * 3 % MOD
        total = (total + count * power) % MOD
    return total
