def max_run_time(n: int, batteries: list[int]) -> int:
    # Wrong on purpose: each computer keeps one of the largest batteries and spares are never pooled.
    return sorted(batteries, reverse=True)[n - 1]
