def max_good_wakeups(hours: int, low: int, high: int, sleeps: list[int]) -> int:
    # Try both sleeps on every night, and keep the most good wake-ups of any plan.
    wakes = []
    most = 0

    def try_from(night: int, hour: int) -> None:
        nonlocal most
        if night == len(sleeps):
            good = sum(1 for wake in wakes if low <= wake <= high)
            most = max(most, good)
            return
        for sleep in (sleeps[night], sleeps[night] - 1):
            wake = (hour + sleep) % hours
            wakes.append(wake)
            try_from(night + 1, wake)
            wakes.pop()

    try_from(0, 0)
    return most
