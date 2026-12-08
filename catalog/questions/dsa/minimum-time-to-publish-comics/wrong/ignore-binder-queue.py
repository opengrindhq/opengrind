import heapq


def min_time_to_publish_comics(comics: int, printing: list[int], binders: int, minutes: int) -> int:
    # Wrong on purpose: assumes every printed comic gets a binding machine straight away.
    heap = [(t, t) for t in printing]
    heapq.heapify(heap)
    last_ready = 0
    for _ in range(comics):
        ready, t = heapq.heappop(heap)
        heapq.heappush(heap, (ready + t, t))
        last_ready = ready
    return last_ready + minutes
