def split_array(nums: list[int], k: int) -> int:
    # Wrong on purpose: the search starts at the average share, so a single large number is never checked.
    def parts_needed(cap: int) -> int:
        parts, current = 1, 0
        for x in nums:
            if current + x > cap:
                parts += 1
                current = x
            else:
                current += x
        return parts

    lo = -(-sum(nums) // k)
    hi = sum(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        if parts_needed(mid) <= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
