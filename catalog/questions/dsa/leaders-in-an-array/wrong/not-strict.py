def leaders(nums: list[int]) -> list[int]:
    # Wrong on purpose: counts a tie with the largest value on the right as a leader.
    result = []
    best = None
    for value in reversed(nums):
        if best is None or value >= best:
            result.append(value)
            best = value
    result.reverse()
    return result
