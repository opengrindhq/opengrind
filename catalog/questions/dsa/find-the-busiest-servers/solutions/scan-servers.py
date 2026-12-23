def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    free_at = [0] * k  # the moment each server is free again
    handled = [0] * k
    for i, (t, need) in enumerate(zip(arrival, load)):
        start = i % k
        server = -1  # nobody has taken it yet
        for step in range(k):
            candidate = (start + step) % k
            if free_at[candidate] <= t:
                server = candidate
                break
        if server == -1:
            continue  # every server is busy: dropped
        finish = t + need
        free_at[server] = finish
        handled[server] += 1
    best = max(handled)
    busiest = [s for s in range(k) if handled[s] == best]
    return busiest
