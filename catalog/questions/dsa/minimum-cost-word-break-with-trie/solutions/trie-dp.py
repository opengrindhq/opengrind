def min_cost_split(s: str, words: list[str], costs: list[int]) -> list[int]:
    mod = 1000000007
    # Each node maps a letter to the next node. A node where a word ends also has a 'cost',
    # a key no single letter can clash with.
    root = {}
    for word, price in zip(words, costs):
        node = root
        for ch in word:
            node = node.setdefault(ch, {})
        node['cost'] = price
    n = len(s)
    inf = float('inf')
    # best[i] and ways[i]: the lowest cost of splitting s[i:], and how many splits reach it.
    best = [inf] * (n + 1)
    ways = [0] * (n + 1)
    best[n] = 0
    ways[n] = 1
    for i in range(n - 1, -1, -1):
        node = root
        for j in range(i, n):
            child = node.get(s[j])
            if child is None:
                break
            node = child
            cost = node.get('cost')
            end = j + 1
            rest = best[end]
            if cost is not None and rest != inf:
                total = cost + rest
                if total < best[i]:
                    best[i] = total
                    ways[i] = ways[end]
                elif total == best[i]:
                    ways[i] = (ways[i] + ways[end]) % mod
    if best[0] == inf:
        return [-1, 0]
    return [best[0], ways[0]]
