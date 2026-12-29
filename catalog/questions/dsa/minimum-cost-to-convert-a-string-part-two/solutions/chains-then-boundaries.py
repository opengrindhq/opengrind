INF = float("inf")


def minimum_cost(source: str, target: str, original: list[str], changed: list[str], cost: list[int]) -> int:
    # Number every rule text, and find the cheapest chain of rules between each pair of texts.
    ids = {text: number for number, text in enumerate(dict.fromkeys(original + changed))}
    dist = cheapest_chains(ids, original, changed, cost)

    # A prefix tree over the rule texts. Where a text ends, "$" holds the text.
    root = {}
    for text in ids:
        node = root
        for ch in text:
            node = node.setdefault(ch, {})
        node["$"] = text

    # best[p] is the least cost to put the first p letters right.
    n = len(source)
    best = [0] + [INF] * n
    for start in range(n):
        if best[start] == INF:
            continue
        if source[start] == target[start] and best[start] < best[start + 1]:
            best[start + 1] = best[start]
        # Walk both strings down the tree together, one letter a pass.
        x = y = root
        for stop in range(start + 1, n + 1):
            x, y = x.get(source[stop - 1]), y.get(target[stop - 1])
            if x is None or y is None:
                break
            if "$" in x and "$" in y:
                chain = dist[ids[x["$"]]][ids[y["$"]]]
                if best[start] + chain < best[stop]:
                    best[stop] = best[start] + chain
    return -1 if best[n] == INF else best[n]


def cheapest_chains(ids, original, changed, cost):
    m = len(ids)
    dist = [[0 if a == b else INF for b in range(m)] for a in range(m)]
    for old, new, price in zip(original, changed, cost):
        dist[ids[old]][ids[new]] = min(dist[ids[old]][ids[new]], price)
    for k in range(m):
        for i in [i for i in range(m) if i != k and dist[i][k] < INF]:
            dist[i] = [min(known, dist[i][k] + rest) for known, rest in zip(dist[i], dist[k])]
    return dist
