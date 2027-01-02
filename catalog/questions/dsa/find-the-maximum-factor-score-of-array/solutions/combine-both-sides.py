from math import gcd


def lcm(a: int, b: int) -> int:
    return a // gcd(a, b) * b


def max_score(nums: list[int]) -> int:
    before_gcd, before_lcm = [], []
    all_gcd, all_lcm = 0, 1
    for x in nums:
        # Store the pair for the numbers before x, then take x in.
        before_gcd.append(all_gcd)
        before_lcm.append(all_lcm)
        all_gcd = gcd(all_gcd, x)
        all_lcm = lcm(all_lcm, x)
    best = all_gcd * all_lcm  # nothing dropped

    after_gcd, after_lcm = 0, 1
    for i in range(len(nums) - 1, -1, -1):
        # Drop nums[i]: join the numbers before it with the numbers after it.
        g = gcd(before_gcd[i], after_gcd)
        l = lcm(before_lcm[i], after_lcm)
        score = g * l
        best = max(best, score)
        after_gcd = gcd(after_gcd, nums[i])
        after_lcm = lcm(after_lcm, nums[i])
    return best
