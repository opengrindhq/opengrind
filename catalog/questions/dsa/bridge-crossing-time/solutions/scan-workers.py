def find_crossing_time(n: int, k: int, time: list[list[int]]) -> int:
    sums = [w[0] + w[2] for w in time]  # a larger sum is a less efficient worker
    bank = ["left"] * k
    ready_at = [0] * k  # the minute each worker finishes its step
    to_pick = n
    arrived = 0
    t = 0
    while True:
        w = -1
        for i in range(k):
            if ready_at[i] > t or (bank[i] == "left" and to_pick == 0):
                continue  # still busy, or no box left to fetch
            if w == -1:
                w = i
            elif bank[i] != bank[w]:
                if bank[i] == "right":
                    w = i  # the right bank goes first
            elif sums[i] >= sums[w]:
                w = i  # a tie goes to the larger number
        if w == -1:
            # Nobody can cross yet, so wait for the next worker to finish a step.
            t = min(minute for minute in ready_at if minute > t)
        elif bank[w] == "right":
            t += time[w][2]
            arrived += 1
            bank[w] = "left"
            ready_at[w] = t + time[w][3]
            if arrived == n:
                return t
        else:
            t += time[w][0]
            to_pick -= 1
            bank[w] = "right"
            ready_at[w] = t + time[w][1]
