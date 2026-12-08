import heapq
from collections import Counter, deque


def rearrange_string(s: str, k: int) -> str:
    # Wrong on purpose: rounds the number of slots down, so it refuses strings that can be rearranged.
    if k <= 1:
        return s
    counts = Counter(s)
    if max(counts.values()) > len(s) // k:
        return ""
    heap = [(-count, ch) for ch, count in counts.items()]
    heapq.heapify(heap)
    cooling = deque()
    out = []
    while heap:
        neg, ch = heapq.heappop(heap)
        out.append(ch)
        cooling.append((neg + 1, ch))
        if len(cooling) == k:
            neg_left, letter = cooling.popleft()
            if neg_left < 0:
                heapq.heappush(heap, (neg_left, letter))
    return "".join(out) if len(out) == len(s) else ""
