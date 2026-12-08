import heapq


def min_time_to_publish_comics(comics: int, printing: list[int], binders: int, minutes: int) -> int:
    # Each heap entry is (time the printer is free, minutes it takes to print one comic).
    heap = [(t, t) for t in printing]
    heapq.heapify(heap)
    finish = []
    for j in range(comics):
        ready, t = heapq.heappop(heap)
        heapq.heappush(heap, (ready + t, t))
        free_at = finish[j - binders] if j >= binders else 0
        finish.append(max(ready, free_at) + minutes)
    return finish[-1]
