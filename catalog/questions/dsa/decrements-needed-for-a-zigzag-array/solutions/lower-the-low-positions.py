def moves_to_make_zigzag(nums: list[int]) -> int:
    n = len(nums)
    best = None
    for low_start in (0, 1):
        # Positions with this parity are the low ones, and each must stay below its neighbours.
        total = 0
        for i in range(low_start, n, 2):
            neighbours = []
            if i > 0:
                neighbours.append(nums[i - 1])
            if i + 1 < n:
                neighbours.append(nums[i + 1])
            if neighbours:
                smaller = min(neighbours)
                target = smaller - 1
                drop = max(0, nums[i] - target)
                total += drop
        if best is None or total < best:
            best = total
    return best
