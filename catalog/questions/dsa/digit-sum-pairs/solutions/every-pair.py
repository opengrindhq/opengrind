def add_digits(number):
    total = 0
    rest = number
    while rest > 0:
        total += rest % 10
        rest //= 10
    return total


def count_equal_digit_sum_pairs(nums):
    sums = []
    for number in nums:
        sums.append(add_digits(number))
    pairs = 0
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            if sums[i] == sums[j]:
                pairs += 1
    return pairs if pairs > 0 else -1
