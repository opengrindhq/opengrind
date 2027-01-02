def moves_to_make_zigzag(nums: list[int]) -> int:
    n = len(nums)
    best = None
    for low_start in (0, 1):
        # Each pattern starts from a fresh copy, since the moves below change it.
        heights = nums[:]
        total = 0
        for i in range(low_start, n, 2):
            neighbours = []
            if i > 0:
                neighbours.append(heights[i - 1])
            if i + 1 < n:
                neighbours.append(heights[i + 1])
            if neighbours:
                smaller = min(neighbours)
                while heights[i] >= smaller:
                    heights[i] -= 1
                    total += 1
        if best is None or total < best:
            best = total
    return best
