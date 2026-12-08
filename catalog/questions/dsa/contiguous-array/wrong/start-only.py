def find_max_length(nums: list[int]) -> int:
    # Wrong on purpose: only considers stretches that begin at the first value.
    balance = 0
    best = 0
    for i, value in enumerate(nums):
        balance += 1 if value == 1 else -1
        if balance == 0:
            best = i + 1
    return best
