def count_servers(n: int, logs: list[list[int]], x: int, queries: list[int]) -> list[int]:
    by_time = sorted(logs, key=lambda log: log[1])
    order = sorted(range(len(queries)), key=lambda i: queries[i])
    hits = [0] * (n + 1)  # requests from each server inside the current window
    active = 0  # servers with at least one request inside the window
    added = removed = 0
    answer = [0] * len(queries)
    for i in order:
        q = queries[i]
        start = q - x
        while added < len(by_time) and by_time[added][1] <= q:
            server = by_time[added][0]
            if hits[server] == 0:
                active += 1
            hits[server] += 1
            added += 1
        while removed < added and by_time[removed][1] < start:
            server = by_time[removed][0]
            hits[server] -= 1
            if hits[server] == 0:
                active -= 1
            removed += 1
        answer[i] = n - active
    return answer
