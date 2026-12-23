def find_max_length(nums: list[int]) -> int:
    # Wrong on purpose: keeps the most recent place for each total, so long stretches are missed.
    latest = {0: -1}
    balance = 0
    best = 0
    for i, value in enumerate(nums):
        balance += 1 if value == 1 else -1
        if balance in latest:
            before = latest[balance]
            length = i - before
            best = max(best, length)
        latest[balance] = i
    return best
