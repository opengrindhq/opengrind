def find_max_length(nums: list[int]) -> int:
    first_seen = {0: -1}  # each total's first position; 0 comes before the list
    balance = 0
    best = 0
    for i, value in enumerate(nums):
        balance += 1 if value == 1 else -1
        length = 0
        if balance in first_seen:
            before = first_seen[balance]
            length = i - before  # the values after before, up to i, cancel out
        else:
            first_seen[balance] = i  # only the first position, never a later one
        best = max(best, length)
    return best
