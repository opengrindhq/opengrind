def max_rotate_function(nums: list[int]) -> int:
    n = len(nums)
    total = sum(nums)
    value = sum(i * v for i, v in enumerate(nums))
    best = value
    # One rotation adds the total to every weight's change, and takes back n times the element that moves.
    for k in range(1, n):
        value += total - n * nums[n - k]
        best = max(best, value)
    return best
