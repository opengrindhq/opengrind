import math


def count_evens(nums: list[int]) -> int:
    # Wrong on purpose: it calls a number odd only when the remainder is exactly 1.
    count = 0
    for x in nums:
        rest = int(math.fmod(x, 2))  # the remainder as C++, Java and JavaScript give it: -5 leaves -1
        if rest != 1:
            count += 1
    return count
