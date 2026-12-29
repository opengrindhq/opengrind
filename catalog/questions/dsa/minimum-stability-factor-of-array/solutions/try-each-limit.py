from math import gcd


def min_stability_factor(nums: list[int], max_c: int) -> int:
    n = len(nums)
    for limit in range(n + 1):
        length = limit + 1  # a good slice this long would be over the limit
        count = 0
        last = -1  # index of the last entry changed
        for start in range(n - length + 1):
            end = start + length - 1
            broken = start <= last  # the window already holds a changed entry
            if broken:
                continue
            shared = gcd(*nums[start : end + 1])
            if shared >= 2:
                last = end  # changing the last entry breaks the most later windows
                count += 1
                if count > max_c:
                    break
        if count <= max_c:
            return limit
    return n
