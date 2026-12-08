import heapq
from collections import defaultdict, deque


def sniping_detection(user_ids: list[int], timestamps: list[int], k: int, w: int) -> list[list[int]]:
    windows = defaultdict(deque)
    heap: list[int] = []
    out = []
    for uid, t in zip(user_ids, timestamps):
        dq = windows[uid]
        dq.append(t)
        while dq and dq[0] <= t - w:
            dq.popleft()
        if len(dq) >= k:
            heapq.heappush(heap, uid)
        answer = -1
        while heap:
            top = heap[0]
            d = windows[top]
            while d and d[0] <= t - w:
                d.popleft()
            if len(d) >= k:
                answer = top
                break
            heapq.heappop(heap)
        out.append([1 if len(dq) >= k else 0, answer])
    return out
