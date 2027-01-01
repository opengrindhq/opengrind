def _gcd(a: int, b: int) -> int:
    while b:
        a, b = b, a % b
    return a


def count_beautiful_pairs(nums: list[int]) -> int:
    total = 0
    for i in range(len(nums) - 1):
        leading = int(str(nums[i])[0])
        for j in range(i + 1, len(nums)):
            last = nums[j] % 10
            shared = _gcd(leading, last)
            if shared == 1:
                total += 1
    return total
