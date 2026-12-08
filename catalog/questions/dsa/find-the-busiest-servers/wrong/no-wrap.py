def busiest_servers(k: int, arrival: list[int], load: list[int]) -> list[int]:
    # Wrong on purpose: searches forward from the preferred server and never wraps around.
    free_at = [0] * k
    handled = [0] * k
    for i, (t, need) in enumerate(zip(arrival, load)):
        for server in range(i % k, k):
            if free_at[server] <= t:
                free_at[server] = t + need
                handled[server] += 1
                break
    best = max(handled)
    return [s for s in range(k) if handled[s] == best]
