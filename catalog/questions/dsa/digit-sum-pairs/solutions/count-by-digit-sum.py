def add_digits(number):
    total = 0
    rest = number
    while rest > 0:
        total += rest % 10
        rest //= 10
    return total


def count_equal_digit_sum_pairs(nums):
    seen = {}
    pairs = 0
    for number in nums:
        digit_sum = add_digits(number)
        before = seen.get(digit_sum, 0)  # each earlier match makes one pair with this number
        pairs += before
        seen[digit_sum] = before + 1
    return pairs if pairs > 0 else -1
