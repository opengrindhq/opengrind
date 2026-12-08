import heapq


def min_cost(s: str, m: int) -> int:
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord('a')] += 1
    heap = [-c for c in counts if c > 0]
    heapq.heapify(heap)
    for _ in range(m):
        if not heap:
            break
        biggest = -heapq.heappop(heap)
        if biggest > 1:
            heapq.heappush(heap, -(biggest - 1))
    return sum(c * c for c in heap)
