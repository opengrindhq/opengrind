def min_size_subarray(nums: list[int], target: int) -> int:
    # Wrong on purpose: only two copies of nums are searched, so a run that needs more copies is never found.
    doubled = nums + nums
    best = -1
    for start in range(len(doubled)):
        total = 0
        for end in range(start, len(doubled)):
            total += doubled[end]
            if total == target:
                length = end - start + 1
                if best == -1 or length < best:
                    best = length
            if total > target:
                break
    return best
