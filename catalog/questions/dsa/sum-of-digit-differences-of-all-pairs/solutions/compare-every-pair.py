def sum_digit_differences(nums: list[int]) -> int:
    digits = [str(x) for x in nums]
    total = 0
    for i in range(len(digits)):
        for j in range(i + 1, len(digits)):
            total += sum(a != b for a, b in zip(digits[i], digits[j]))
    return total
