import heapq
from collections import defaultdict, deque


def sniping_detection(user_ids: list[int], timestamps: list[int], k: int, w: int) -> list[list[int]]:
    windows = defaultdict(deque)  # user -> the times of their recent bids
    heap: list[int] = []  # users who may qualify, smallest ID in front
    out = []
    for uid, t in zip(user_ids, timestamps):
        cutoff = t - w  # a bid at or before this time no longer counts
        mine = windows[uid]
        mine.append(t)
        while mine and mine[0] <= cutoff:
            mine.popleft()
        qualifies = 1 if len(mine) >= k else 0
        if qualifies:
            heapq.heappush(heap, uid)
        smallest = -1
        while heap:
            front = heap[0]
            times = windows[front]
            while times and times[0] <= cutoff:
                times.popleft()
            live = len(times)
            if live >= k:
                smallest = front
                break
            heapq.heappop(heap)
        out.append([qualifies, smallest])
    return out
