def minimum_cost(target, words, costs):
    # Prefix tree of the words. Node 0 is the root; cheapest[node] is the cheapest word ending there, or None.
    children = [{}]
    cheapest = [None]
    for word, cost in zip(words, costs):
        node = 0
        for letter in word:
            nxt = children[node].get(letter)
            if nxt is None:
                nxt = len(children)
                children.append({})
                cheapest.append(None)
                children[node][letter] = nxt
            node = nxt
        if cheapest[node] is None or cost < cheapest[node]:
            cheapest[node] = cost

    n = len(target)
    INF = float("inf")
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building target[:i]
    best[0] = 0
    for start in range(n):
        if best[start] == INF:
            continue
        node = 0
        for end in range(start, n):
            node = children[node].get(target[end])
            if node is None:
                break
            if cheapest[node] is not None:
                best[end + 1] = min(best[end + 1], best[start] + cheapest[node])
    return best[n] if best[n] != INF else -1
