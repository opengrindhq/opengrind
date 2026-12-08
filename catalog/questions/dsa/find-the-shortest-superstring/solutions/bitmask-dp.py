def shortest_superstring(words: list[str]) -> str:
    n = len(words)

    def overlap(a: str, b: str) -> int:
        # The longest end of a that is also the start of b. A full word can't count: no word is a piece of another.
        for k in range(min(len(a), len(b)) - 1, 0, -1):
            if a.endswith(b[:k]):
                return k
        return 0

    ov = [[overlap(words[i], words[j]) if i != j else 0 for j in range(n)] for i in range(n)]
    full = (1 << n) - 1
    INF = float("inf")
    # cost[mask][last]: the shortest glued length of the words in mask, ending with word `last`.
    cost = [[INF] * n for _ in range(1 << n)]
    prev = [[-1] * n for _ in range(1 << n)]
    for i in range(n):
        cost[1 << i][i] = len(words[i])
    for mask in range(1, full + 1):
        for last in range(n):
            if not (mask >> last) & 1 or cost[mask][last] == INF:
                continue
            for nxt in range(n):
                if (mask >> nxt) & 1:
                    continue
                new_mask = mask | (1 << nxt)
                c = cost[mask][last] + len(words[nxt]) - ov[last][nxt]
                if c < cost[new_mask][nxt]:
                    cost[new_mask][nxt] = c
                    prev[new_mask][nxt] = last

    # Walk back from the best last word to get the order, then glue the words in that order.
    last = min(range(n), key=lambda j: cost[full][j])
    order = []
    mask = full
    while last != -1:
        order.append(last)
        before = prev[mask][last]
        mask ^= 1 << last
        last = before
    order.reverse()

    text = words[order[0]]
    for a, b in zip(order, order[1:]):
        text += words[b][ov[a][b]:]
    return text
