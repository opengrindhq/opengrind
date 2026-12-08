def max_run_time(n: int, batteries: list[int]) -> int:
    t = 0
    while sum(min(b, t + 1) for b in batteries) >= n * (t + 1):
        t += 1
    return t
