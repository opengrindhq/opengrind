def split_array(nums: list[int], k: int) -> int:
    # Wrong on purpose: close a part as soon as the next number would pass the average share, and dump what is
    # left into the last part.
    target = -(-sum(nums) // k)
    parts = []
    current = 0
    for x in nums:
        if current + x > target and current > 0 and len(parts) < k - 1:
            parts.append(current)
            current = 0
        current += x
    parts.append(current)
    return max(parts)
