def minimum_cost(target, words, costs):
    INF = float("inf")
    # Prefix tree of the words. cost[node] is the cheapest word ending exactly there, depth[node] its length.
    children = [{}]
    parent = [None]
    letter = [""]
    cost = [INF]
    depth = [0]
    for word, price in zip(words, costs):
        node = 0
        for ch in word:
            if ch not in children[node]:
                children[node][ch] = len(children)
                children.append({})
                parent.append(node)
                letter.append(ch)
                cost.append(INF)
                depth.append(depth[node] + 1)
            node = children[node][ch]
        cost[node] = min(cost[node], price)

    # Failure links: fail[node] is the longest proper suffix of the node's text that is also a node. out[node] is
    # the nearest node on its chain of links (itself included) that ends a word, or 0 if none.
    fail = [0] * len(children)
    out = [0] * len(children)
    queue = list(children[0].values())
    for node in queue:  # the list grows while we walk it, which gives breadth-first order
        if parent[node] != 0:
            link = fail[parent[node]]
            while link and letter[node] not in children[link]:
                link = fail[link]
            fail[node] = children[link].get(letter[node], 0)
        out[node] = node if cost[node] < INF else out[fail[node]]
        queue.extend(children[node].values())

    n = len(target)
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building the first i letters
    best[0] = 0
    state = 0
    for end in range(1, n + 1):
        ch = target[end - 1]
        while state and ch not in children[state]:
            state = fail[state]
        state = children[state].get(ch, 0)
        match = out[state]
        # Every word ending here is on this chain, and no two have the same length.
        while match:
            start = end - depth[match]
            total = best[start] + cost[match]
            if total < best[end]:
                best[end] = total
            match = out[fail[match]]
    return best[n] if best[n] != INF else -1
