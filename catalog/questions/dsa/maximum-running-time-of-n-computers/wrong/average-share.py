def max_run_time(n: int, batteries: list[int]) -> int:
    # Wrong on purpose: share the total charge evenly among the computers.
    return sum(batteries) // n
