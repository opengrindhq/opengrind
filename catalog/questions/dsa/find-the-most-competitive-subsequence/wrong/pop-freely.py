def most_competitive(nums: list[int], k: int) -> list[int]:
    picks: list[int] = []
    for value in nums:
        while picks and picks[-1] > value:
            picks.pop()
        picks.append(value)
    return picks[:k]
