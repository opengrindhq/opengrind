def max_run_time(n: int, batteries: list[int]) -> int:
    best = 0  # the longest run known to work
    while True:
        minutes = best + 1
        # In a run of this length a battery can serve for at most the whole run.
        usable = sum(min(charge, minutes) for charge in batteries)
        needed = n * minutes
        if usable < needed:
            return best  # this run is too long, so every longer one is too
        best = minutes
