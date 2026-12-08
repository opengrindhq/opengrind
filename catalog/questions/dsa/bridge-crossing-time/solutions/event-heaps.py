import heapq


def find_crossing_time(n: int, k: int, time: list[list[int]]) -> int:
    # Sorting by left + right keeps ties in index order, so the last worker is the least efficient one.
    workers = sorted(time, key=lambda w: w[0] + w[2])
    waiting_left = [-w for w in range(k)]  # negated, so the top of the heap is the largest index
    heapq.heapify(waiting_left)
    waiting_right = []
    picking = []  # (minute the pick ends, worker)
    putting = []  # (minute the put ends, worker)
    to_pick = n
    arrived = 0
    t = 0
    while True:
        while putting and putting[0][0] <= t:
            heapq.heappush(waiting_left, -heapq.heappop(putting)[1])
        while picking and picking[0][0] <= t:
            heapq.heappush(waiting_right, -heapq.heappop(picking)[1])
        if waiting_right:
            w = -heapq.heappop(waiting_right)
            t += workers[w][2]
            arrived += 1
            if arrived == n:
                return t
            heapq.heappush(putting, (t + workers[w][3], w))
        elif waiting_left and to_pick > 0:
            w = -heapq.heappop(waiting_left)
            t += workers[w][0]
            to_pick -= 1
            heapq.heappush(picking, (t + workers[w][1], w))
        else:
            # The bridge stays free until the next worker finishes a step.
            t = min(q[0][0] for q in (picking, putting) if q)
