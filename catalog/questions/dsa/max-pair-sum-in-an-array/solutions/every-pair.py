def max_sum(nums: list[int]) -> int:
    digits = []  # the largest digit of each number
    for x in nums:
        digit, rest = 0, x
        while rest > 0:
            digit = max(digit, rest % 10)
            rest //= 10
        digits.append(digit)
    best = -1
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            total = nums[i] + nums[j]
            if digits[i] == digits[j]:
                best = max(best, total)
    return best
