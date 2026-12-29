import heapq


def min_cost(s: str, m: int) -> int:
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord('a')] += 1
    cost = sum(c * c for c in counts)
    heap = [-c for c in counts if c > 0]  # negated, so the largest count comes out first
    heapq.heapify(heap)
    for _ in range(m):
        if not heap:
            break
        biggest = -heapq.heappop(heap)
        saving = 2 * biggest - 1  # one letter fewer in the largest group
        cost -= saving
        if biggest > 1:
            heapq.heappush(heap, -(biggest - 1))
    return cost
