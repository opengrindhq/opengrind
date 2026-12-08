import heapq


def min_product_path(n: int, edges: list[list[int]], src: int, dest: int) -> int:
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
    best = [None] * n
    best[src] = 1
    heap = [(1, src)]
    done = [False] * n
    while heap:
        prod, u = heapq.heappop(heap)
        if done[u]:
            continue
        done[u] = True
        if u == dest:
            return prod
        for v, w in adj[u]:
            nxt = prod * w
            if not done[v] and (best[v] is None or nxt < best[v]):
                best[v] = nxt
                heapq.heappush(heap, (nxt, v))
    return -1
