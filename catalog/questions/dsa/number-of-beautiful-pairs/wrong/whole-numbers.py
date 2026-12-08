def _gcd(a: int, b: int) -> int:
    while b:
        a, b = b, a % b
    return a


def count_beautiful_pairs(nums: list[int]) -> int:
    # Wrong on purpose: tests the whole numbers for a common factor instead of their leading and final digits.
    total = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if _gcd(nums[i], nums[j]) == 1:
                total += 1
    return total
