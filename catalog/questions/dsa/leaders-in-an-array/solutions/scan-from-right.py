def leaders(nums: list[int]) -> list[int]:
    result = []
    best = None
    for value in reversed(nums):
        if best is None or value > best:
            result.append(value)
            best = value
    result.reverse()
    return result
