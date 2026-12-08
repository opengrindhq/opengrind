INF = float("inf")


def minimum_cost(source: str, target: str, original: list[str], changed: list[str], cost: list[int]) -> int:
    # Number every rule text, then find the cheapest chain of rules between each pair of texts.
    ids = {}
    for text in original + changed:
        ids.setdefault(text, len(ids))
    m = len(ids)
    dist = [[INF] * m for _ in range(m)]
    for i in range(m):
        dist[i][i] = 0
    for a, b, price in zip(original, changed, cost):
        dist[ids[a]][ids[b]] = min(dist[ids[a]][ids[b]], price)
    for k in range(m):
        for i in range(m):
            if dist[i][k] < INF:
                dist[i] = [min(x, dist[i][k] + y) for x, y in zip(dist[i], dist[k])]

    # A prefix tree over the rule texts: walking from a start lists every rule text beginning there.
    child = [{}]
    finish = [-1]
    for text, idx in ids.items():
        node = 0
        for ch in text:
            if ch not in child[node]:
                child[node][ch] = len(child)
                child.append({})
                finish.append(-1)
            node = child[node][ch]
        finish[node] = idx

    def texts_at(s, start):
        found = {}
        node = 0
        for k in range(start, len(s)):
            node = child[node].get(s[k])
            if node is None:
                break
            if finish[node] >= 0:
                found[k - start + 1] = finish[node]
        return found

    n = len(source)
    best = [INF] * (n + 1)
    best[0] = 0
    for start in range(n):
        if best[start] == INF:
            continue
        if source[start] == target[start]:
            best[start + 1] = min(best[start + 1], best[start])
        from_source = texts_at(source, start)
        from_target = texts_at(target, start)
        for length, a in from_source.items():
            if length in from_target:
                b = from_target[length]
                best[start + length] = min(best[start + length], best[start] + dist[a][b])
    return -1 if best[n] == INF else best[n]
