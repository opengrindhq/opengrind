def min_cost_split(s: str, words: list[str], costs: list[int]) -> list[int]:
    mod = 1000000007
    root = {}
    for word, cost in zip(words, costs):
        node = root
        for ch in word:
            node = node.setdefault(ch, {})
        node[None] = cost
    n = len(s)
    inf = float('inf')
    best = [inf] * (n + 1)
    ways = [0] * (n + 1)
    best[n] = 0
    ways[n] = 1
    for i in range(n - 1, -1, -1):
        node = root
        for j in range(i, n):
            node = node.get(s[j])
            if node is None:
                break
            if None in node and best[j + 1] != inf:
                cand = node[None] + best[j + 1]
                if cand < best[i]:
                    best[i] = cand
                    ways[i] = ways[j + 1]
                elif cand == best[i]:
                    ways[i] = (ways[i] + ways[j + 1]) % mod
    if best[0] == inf:
        return [-1, 0]
    return [best[0], ways[0]]
