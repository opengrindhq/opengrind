def min_size_subarray(nums: list[int], target: int) -> int:
    n = len(nums)
    total = sum(nums)
    full, rest = divmod(target, total)
    if rest == 0:
        return full * n
    doubled = nums + nums
    best = -1
    left = 0
    window = 0
    for right, value in enumerate(doubled):
        window += value
        while window > rest:
            window -= doubled[left]
            left += 1
        if window == rest:
            length = right - left + 1
            if best == -1 or length < best:
                best = length
    return -1 if best == -1 else full * n + best
