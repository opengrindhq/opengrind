def separate_digits(nums: list[int]) -> list[int]:
    # Wrong on purpose: digits are taken from the right end, so each number comes out backwards.
    answer = []
    for x in nums:
        rest = x
        while rest > 0:
            digit = rest % 10
            answer.append(digit)
            rest //= 10
    return answer
