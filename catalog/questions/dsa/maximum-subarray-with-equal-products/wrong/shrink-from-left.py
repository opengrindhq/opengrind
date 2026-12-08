from math import gcd


def balanced(run: list[int]) -> bool:
    product, lcm, g = 1, 1, 0
    for v in run:
        product *= v
        lcm = lcm * v // gcd(lcm, v)
        g = gcd(g, v)
    return product == lcm * g


def max_length(nums: list[int]) -> int:
    # Wrong on purpose: shrinks the window from the left whenever the run is not balanced.
    best = 0
    left = 0
    for right in range(len(nums)):
        while left <= right and not balanced(nums[left : right + 1]):
            left += 1
        best = max(best, right - left + 1)
    return best
