def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    free_at = [0] * k  # the moment each server is free again
    handled = [0] * k
    for i, (t, need) in enumerate(zip(arrival, load)):
        start = i % k
        for step in range(k):
            server = (start + step) % k
            if free_at[server] <= t:
                free_at[server] = t + need
                handled[server] += 1
                break
    best = max(handled)
    return [s for s in range(k) if handled[s] == best]
