def split_array(nums: list[int], k: int) -> int:
    def parts_needed(cap: int) -> int:
        parts, current = 1, 0
        for x in nums:
            if current + x > cap:
                parts += 1
                current = x
            else:
                current += x
        return parts

    total = sum(nums)
    lo, hi = max(nums), total
    while lo < hi:
        mid = (lo + hi) // 2
        parts = parts_needed(mid)
        if parts <= k:
            hi = mid  # mid works, so every larger cap does too; mid may still be the smallest
        else:
            lo = mid + 1  # mid fails, so every smaller cap does too
    return lo
