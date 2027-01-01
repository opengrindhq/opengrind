def count_servers(n: int, logs: list[list[int]], x: int, queries: list[int]) -> list[int]:
    # Wrong on purpose: a server stops being busy as soon as any one of its requests leaves the window.
    by_time = sorted(logs, key=lambda log: log[1])
    order = sorted(range(len(queries)), key=lambda i: queries[i])
    busy = set()
    added = removed = 0
    answer = [0] * len(queries)
    for i in order:
        q = queries[i]
        start = q - x
        while added < len(by_time) and by_time[added][1] <= q:
            busy.add(by_time[added][0])
            added += 1
        while removed < added and by_time[removed][1] < start:
            busy.discard(by_time[removed][0])
            removed += 1
        answer[i] = n - len(busy)
    return answer
