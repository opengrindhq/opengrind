def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    # Wrong on purpose: the preferred server comes from the number of handled requests, not the request's index.
    free_at = [0] * k
    handled = [0] * k
    taken = 0
    for t, need in zip(arrival, load):
        for step in range(k):
            server = (taken + step) % k
            if free_at[server] <= t:
                free_at[server] = t + need
                handled[server] += 1
                taken += 1
                break
    best = max(handled)
    return [s for s in range(k) if handled[s] == best]
