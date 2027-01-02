def max_partition_value(nums: list[int], k: int) -> int:
    n = len(nums)
    NEG = float("-inf")  # marks a prefix that can't be split into this many parts
    prev = [NEG] * (n + 1)
    prev[0] = 0
    for parts in range(1, k + 1):
        # cur[end] is the best total for the first end numbers in this many parts; prev is for one part fewer.
        cur = [NEG] * (n + 1)
        for end in range(parts, n + 1):
            lo = hi = nums[end - 1]
            total = 0
            for start in range(end - 1, parts - 2, -1):
                # The last part now runs from start to end - 1.
                x = nums[start]
                total += x
                lo = min(lo, x)
                hi = max(hi, x)
                before = prev[start]
                if before != NEG:
                    value = total - lo + hi
                    together = before + value
                    cur[end] = max(cur[end], together)
        prev = cur
    return prev[n]
