def split_array(nums: list[int], k: int) -> int:
    def fill(cap: int) -> list[list[int]]:
        # Keep adding to the open part. Start a new one only when the next number would push it over the cap.
        parts, current = [[]], 0
        for x in nums:
            grown = current + x
            if grown > cap:
                parts.append([x])
                current = x
            else:
                parts[-1].append(x)
                current = grown
        return parts

    # The largest number has to sit in some part, so no smaller cap can hold. The sum of everything always does.
    for cap in range(max(nums), sum(nums) + 1):
        parts = fill(cap)
        needed = len(parts)
        if needed <= k:
            return cap
