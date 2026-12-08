def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    # Wrong on purpose: a server finishing exactly at the arrival time is still treated as busy.
    free_at = [0] * k
    handled = [0] * k
    for i, (t, need) in enumerate(zip(arrival, load)):
        for step in range(k):
            server = (i + step) % k
            if free_at[server] < t:
                free_at[server] = t + need
                handled[server] += 1
                break
    best = max(handled)
    return [s for s in range(k) if handled[s] == best]
