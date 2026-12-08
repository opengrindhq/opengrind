def most_competitive(nums: list[int], k: int) -> list[int]:
    picks: list[int] = []
    n = len(nums)
    for i, value in enumerate(nums):
        # Dropping the top pick is safe only if the picks left plus this value and the ones after it can fill k.
        while picks and picks[-1] > value and len(picks) - 1 + (n - i) >= k:
            picks.pop()
        if len(picks) < k:
            picks.append(value)
    return picks
