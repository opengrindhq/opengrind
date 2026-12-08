def moves_to_make_zigzag(nums: list[int]) -> int:
    # Wrong on purpose: only the pattern with the even positions low is tried.
    n = len(nums)
    total = 0
    for i in range(0, n, 2):
        neighbours = []
        if i > 0:
            neighbours.append(nums[i - 1])
        if i + 1 < n:
            neighbours.append(nums[i + 1])
        if neighbours:
            total += max(0, nums[i] - (min(neighbours) - 1))
    return total
