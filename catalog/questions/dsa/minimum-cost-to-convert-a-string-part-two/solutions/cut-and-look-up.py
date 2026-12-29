INF = float("inf")


def minimum_cost(source: str, target: str, original: list[str], changed: list[str], cost: list[int]) -> int:
    # Number every rule text.
    ids = {text: number for number, text in enumerate(dict.fromkeys(original + changed))}
    m = len(ids)

    # dist[a][b] is the cheapest chain of rules that turns text a into text b.
    dist = [[0 if a == b else INF for b in range(m)] for a in range(m)]
    for old, new, price in zip(original, changed, cost):
        dist[ids[old]][ids[new]] = min(dist[ids[old]][ids[new]], price)
    for k in range(m):
        for i in [i for i in range(m) if i != k and dist[i][k] < INF]:
            row = [min(known, dist[i][k] + rest) for known, rest in zip(dist[i], dist[k])]
            if row != dist[i]:
                dist[i] = row

    # best[p] is the least cost to put the first p letters right.
    n = len(source)
    lengths = sorted({len(text) for text in original})
    best = [0] + [INF] * n
    for start in range(n):
        if best[start] == INF:
            continue
        if source[start] == target[start] and best[start] < best[start + 1]:
            best[start + 1] = best[start]
        for stop in [start + length for length in lengths if start + length <= n]:
            have, want = source[start:stop], target[start:stop]
            if have in ids and want in ids:
                chain = dist[ids[have]][ids[want]]
                if best[start] + chain < best[stop]:
                    best[stop] = best[start] + chain
    return -1 if best[n] == INF else best[n]
