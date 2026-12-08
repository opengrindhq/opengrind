def find_max_length(nums: list[int]) -> int:
    first_seen = {0: -1}  # the empty prefix sits before index 0
    balance = 0
    best = 0
    for i, value in enumerate(nums):
        balance += 1 if value == 1 else -1
        if balance in first_seen:
            best = max(best, i - first_seen[balance])
        else:
            first_seen[balance] = i
    return best
