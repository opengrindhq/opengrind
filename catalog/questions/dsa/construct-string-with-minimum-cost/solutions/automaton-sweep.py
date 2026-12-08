def minimum_cost(target, words, costs):
    INF = float("inf")
    # Prefix tree of the words. cost[node] is the cheapest word ending exactly there, depth[node] its length.
    nxt = [[-1] * 26]
    cost = [INF]
    depth = [0]
    for word, c in zip(words, costs):
        node = 0
        for ch in word:
            k = ord(ch) - 97
            if nxt[node][k] < 0:
                nxt[node][k] = len(nxt)
                nxt.append([-1] * 26)
                cost.append(INF)
                depth.append(depth[node] + 1)
            node = nxt[node][k]
        cost[node] = min(cost[node], c)

    # Failure links: fail[v] is the longest proper suffix of v's text that is also a node. out[v] is the nearest
    # node on the fail chain of v (v included) that ends a word, or 0 if none.
    size = len(nxt)
    fail = [0] * size
    out = [0] * size
    queue = []
    for k in range(26):
        if nxt[0][k] < 0:
            nxt[0][k] = 0
        else:
            queue.append(nxt[0][k])
    for node in queue:  # the list grows while we walk it, which gives breadth-first order
        out[node] = node if cost[node] < INF else out[fail[node]]
        for k in range(26):
            v = nxt[node][k]
            if v < 0:
                nxt[node][k] = nxt[fail[node]][k]
            else:
                fail[v] = nxt[fail[node]][k]
                queue.append(v)

    n = len(target)
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building target[:i]
    best[0] = 0
    state = 0
    for i in range(n):
        state = nxt[state][ord(target[i]) - 97]
        node = out[state]
        # Every word ending here is on this chain, and no two have the same length.
        while node:
            cand = best[i + 1 - depth[node]] + cost[node]
            if cand < best[i + 1]:
                best[i + 1] = cand
            node = out[fail[node]]
    return best[n] if best[n] != INF else -1
