import heapq
from collections import Counter, deque


def rearrange_string(s: str, k: int) -> str:
    if k <= 1:
        return s
    # The heap holds letters that may go next, most copies left first. A letter just placed waits in
    # `cooling` until k - 1 other letters have gone in after it.
    heap = [(-count, ch) for ch, count in Counter(s).items()]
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
