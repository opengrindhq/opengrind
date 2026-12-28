def minimum_cost(nums: list[int], k: int, dist: int) -> int:
    # Wrong on purpose: the window for pieces 2..k holds dist positions, one short of dist + 1.
    need = k - 1
    best = None
    for left in range(1, len(nums) - dist + 1):
        window = sorted(nums[left:left + dist])
        if len(window) < need:
            continue
        cost = sum(window[:need])
        if best is None or cost < best:
            best = cost
    return nums[0] + (best if best is not None else 0)
