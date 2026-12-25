def most_competitive(nums: list[int], k: int) -> list[int]:
    picks: list[int] = []
    n = len(nums)
    for i, value in enumerate(nums):
        rest = n - i  # values still to read, this one included
        while picks and picks[-1] > value:
            below = len(picks) - 1
            longest = below + rest  # the longest list we could still build without the top pick
            if longest < k:
                break
            picks.pop()
        if len(picks) < k:
            picks.append(value)
    return picks
