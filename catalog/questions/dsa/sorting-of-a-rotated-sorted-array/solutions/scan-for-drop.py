def sort_rotated(nums: list[int]) -> list[int]:
    n = len(nums)
    start = 0
    for i in range(1, n):
        before = nums[i - 1]
        value = nums[i]
        if value < before:
            start = i
            break
    out = []
    for k in range(n):
        goal = start + k
        place = goal % n
        moved = nums[place]
        out.append(moved)
    return out
