def max_run_time(n: int, batteries: list[int]) -> int:
    # Even with no charge wasted, the total shared by n computers lasts no longer than high.
    low, high = 0, sum(batteries) // n
    while low < high:
        mid = (low + high + 1) // 2  # rounded up, so that low = mid always moves
        # In a run of mid minutes a battery can serve for at most mid of them.
        usable = sum(min(charge, mid) for charge in batteries)
        needed = n * mid
        if usable >= needed:
            low = mid  # mid works, so every shorter run does too; mid may still be the longest
        else:
            high = mid - 1  # mid is too long, so every longer run is too
    return low
