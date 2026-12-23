import heapq


def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    # tree is a Fenwick tree over server numbers 1..k; it counts the free servers.
    # Every server starts free, and then tree[i] is simply the lowest bit of i.
    tree = [i & -i for i in range(k + 1)]
    steps = [1 << bit for bit in reversed(range(k.bit_length()))]  # block sizes, largest first
    busy = []  # (finish time, server)
    handled = [0] * k

    def update(i: int, delta: int) -> None:
        while i <= k:
            tree[i] += delta
            i += i & -i

    def prefix(i: int) -> int:
        total = 0
        while i > 0:
            total += tree[i]
            i -= i & -i
        return total

    def kth_free(rank: int) -> int:
        # Position (1-based) of the rank-th free server.
        pos = 0
        for step in steps:
            if pos + step <= k and tree[pos + step] < rank:
                pos += step
                rank -= tree[pos]
        return pos + 1

    for i, (t, need) in enumerate(zip(arrival, load)):
        start = i % k
        while busy and busy[0][0] <= t:
            update(heapq.heappop(busy)[1] + 1, 1)
        if len(busy) == k:
            server = -1  # dropped: nobody takes it
            continue
        before = prefix(start)  # free servers numbered below the preferred one
        # Skip those, or wrap to the lowest free server when none lies ahead.
        pick = before + 1 if k - len(busy) > before else 1
        server = kth_free(pick) - 1
        update(server + 1, -1)
        finish = t + need
        heapq.heappush(busy, (finish, server))
        handled[server] += 1

    best = max(handled)
    busiest = [s for s in range(k) if handled[s] == best]
    return busiest
