import heapq


def min_product_path(n: int, edges: list[list[int]], src: int, dest: int) -> int:
    # Wrong on purpose: nodes are visited by smallest total weight, and the product is read off that path.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
    done = [False] * n
    heap = [(0, 1, src)]
    while heap:
        total, prod, u = heapq.heappop(heap)
        if done[u]:
            continue
        done[u] = True
        if u == dest:
            return prod
        for v, w in adj[u]:
            if not done[v]:
                heapq.heappush(heap, (total + w, prod * w, v))
    return -1
