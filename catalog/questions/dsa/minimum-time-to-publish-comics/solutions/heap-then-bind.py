import heapq


def min_time_to_publish_comics(comics: int, printing: list[int], binders: int, minutes: int) -> int:
    # One entry for each printer: (the minute its next comic would be printed, its minutes for one comic).
    heap = [(t, t) for t in printing]
    heapq.heapify(heap)
    finish = []  # finish[j] is the minute comic j is bound
    for j in range(comics):
        ready, t = heapq.heappop(heap)
        next_ready = ready + t
        heapq.heappush(heap, (next_ready, t))
        # Binders free up in order, so comic j gets the binder that comic j - binders used.
        free_at = finish[j - binders] if j >= binders else 0
        start = max(ready, free_at)
        done = start + minutes
        finish.append(done)
    return finish[-1]
