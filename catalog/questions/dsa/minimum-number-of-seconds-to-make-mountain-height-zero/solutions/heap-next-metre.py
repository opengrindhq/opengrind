import heapq


def min_number_of_seconds(mountain_height: int, worker_times: list[int]) -> int:
    # Each entry is (second this worker would finish one more metre, worker, metres it has so far).
    heap = [(time, worker, 0) for worker, time in enumerate(worker_times)]
    heapq.heapify(heap)
    seconds = 0
    for metre in range(1, mountain_height + 1):
        finish, worker, done = heapq.heappop(heap)  # the soonest finisher takes this metre
        seconds = finish  # offers only grow, so the latest one taken is the largest
        done += 1
        extra = worker_times[worker] * (done + 1)  # each metre is slower than the one before
        next_finish = finish + extra
        heapq.heappush(heap, (next_finish, worker, done))
    return seconds
