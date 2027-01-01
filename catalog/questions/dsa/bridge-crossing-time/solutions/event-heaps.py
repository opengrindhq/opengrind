import heapq


def find_crossing_time(n: int, k: int, time: list[list[int]]) -> int:
    # Sorting by left + right keeps ties in index order, so the last worker is the least efficient one.
    workers = sorted(time, key=lambda w: w[0] + w[2])
    waiting_left = [(-w, w) for w in range(k)]  # negated first, so the largest index is on top
    heapq.heapify(waiting_left)
    waiting_right = []
    picking = []  # (minute the pick ends, worker)
    putting = []  # (minute the put ends, worker)
    to_pick = n
    arrived = 0
    t = 0
    while True:
        while putting and putting[0][0] <= t:
            w = heapq.heappop(putting)[1]
            heapq.heappush(waiting_left, (-w, w))
        while picking and picking[0][0] <= t:
            w = heapq.heappop(picking)[1]
            heapq.heappush(waiting_right, (-w, w))
        if waiting_right:
            w = heapq.heappop(waiting_right)[1]
            t += workers[w][2]
            arrived += 1
            ready = t + workers[w][3]
            if arrived == n:
                return t
            heapq.heappush(putting, (ready, w))
        elif waiting_left and to_pick > 0:
            w = heapq.heappop(waiting_left)[1]
            t += workers[w][0]
            to_pick -= 1
            ready = t + workers[w][1]
            heapq.heappush(picking, (ready, w))
        else:
            # The bridge stays free until the next worker finishes a step.
            next_finish = min(q[0][0] for q in (picking, putting) if q)
            t = next_finish
