import heapq


def repair_cars(ranks: list[int], cars: int) -> int:
    # Each entry is (minute this mechanic would finish one more car, rank, cars it has so far).
    heap = [(rank, rank, 0) for rank in ranks]
    heapq.heapify(heap)
    minutes = 0
    for car in range(1, cars + 1):
        finish, rank, done = heapq.heappop(heap)  # the soonest finisher takes this car
        minutes = max(minutes, finish)
        done += 1
        next_finish = rank * (done + 1) ** 2
        heapq.heappush(heap, (next_finish, rank, done))
    return minutes
