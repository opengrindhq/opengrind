def min_connect_cost(servers: list[int]) -> int:
    lo = hi = servers[0]
    for s in servers:
        if s < lo:
            lo = s
        if s > hi:
            hi = s
    # The gaps between neighbours fill the line from lo to hi exactly once.
    return hi - lo
