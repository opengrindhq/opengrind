import heapq


def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    # tree is a Fenwick tree over server numbers 1..k; it counts the free servers.
    # Every server starts free, and then tree[i] is simply the lowest bit of i.
    tree = [0] * (k + 1)
    for i in range(1, k + 1):
        tree[i] = i & -i
    free_total = k
    top = 1 << (k.bit_length() - 1)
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
        pos, step = 0, top
        while step:
            if pos + step <= k and tree[pos + step] < rank:
                pos += step
                rank -= tree[pos]
            step >>= 1
        return pos + 1

    for i, (t, need) in enumerate(zip(arrival, load)):
        while busy and busy[0][0] <= t:
            _, done = heapq.heappop(busy)
            update(done + 1, 1)
            free_total += 1
        if free_total == 0:
            continue
        start = i % k
        before = prefix(start)  # free servers numbered below the preferred one
        if free_total > before:
            server = kth_free(before + 1) - 1
        else:
            server = kth_free(1) - 1
        update(server + 1, -1)
        free_total -= 1
        heapq.heappush(busy, (t + need, server))
        handled[server] += 1

    best = max(handled)
    return [s for s in range(k) if handled[s] == best]
