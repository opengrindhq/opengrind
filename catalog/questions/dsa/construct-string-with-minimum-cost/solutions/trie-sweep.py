def minimum_cost(target, words, costs):
    INF = float("inf")
    # Prefix tree of the words. Node 0 is the root; cost[node] is the cheapest word ending there, or INF.
    children = [{}]
    cost = [INF]
    for word, price in zip(words, costs):
        node = 0
        for ch in word:
            if ch not in children[node]:
                children[node][ch] = len(children)
                children.append({})
                cost.append(INF)
            node = children[node][ch]
        cost[node] = min(cost[node], price)

    n = len(target)
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building the first i letters
    best[0] = 0
    for start in range(n):
        if best[start] == INF:
            continue
        node = 0
        for end in range(start + 1, n + 1):
            node = children[node].get(target[end - 1])
            if node is None:
                break
            total = best[start] + cost[node]
            if total < best[end]:
                best[end] = total
    return best[n] if best[n] != INF else -1
