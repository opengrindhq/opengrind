from math import gcd


def count_distinct_gcds(nums: list[int]) -> int:
    top = max(nums)
    present = bytearray(top + 1)
    for x in nums:
        present[x] = 1
    count = 0
    for d in range(1, top + 1):
        # Step through d, 2d, 3d, ... and keep the ones that are in nums.
        multiples = [m for m in range(d, top + 1, d) if present[m]]
        g = gcd(*multiples)  # 0 when there are none
        if g == d:
            count += 1
    return count
