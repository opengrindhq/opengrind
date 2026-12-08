import heapq


def repair_cars(ranks: list[int], cars: int) -> int:
    # Each entry is (minutes this mechanic would finish at after one more car, rank, cars repaired so far).
    heap = [(rank, rank, 0) for rank in ranks]
    heapq.heapify(heap)
    minutes = 0
    for _ in range(cars):
        finish, rank, done = heapq.heappop(heap)
        minutes = max(minutes, finish)
        done += 1
        heapq.heappush(heap, (rank * (done + 1) ** 2, rank, done))
    return minutes
