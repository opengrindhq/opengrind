import heapq
from collections import Counter, deque


def rearrange_string(s: str, k: int) -> str:
    if k <= 1:
        return s
    left = Counter(s)  # copies of each letter still to place
    # The heap holds the letters that may go next, most copies left first.
    heap = [(-copies, ch) for ch, copies in left.items()]
    heapq.heapify(heap)
    cooling = deque()  # the letters placed last, waiting until k - 1 others have gone in after them
    out = []
    while heap:
        _, ch = heapq.heappop(heap)
        out.append(ch)
        left[ch] -= 1
        cooling.append(ch)
        if len(cooling) == k:
            back = cooling.popleft()  # its wait is over
            if left[back] > 0:
                heapq.heappush(heap, (-left[back], back))
    return "".join(out) if len(out) == len(s) else ""
