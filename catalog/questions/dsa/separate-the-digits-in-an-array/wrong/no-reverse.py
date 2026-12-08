def separate_digits(nums: list[int]) -> list[int]:
    # Wrong on purpose: digits are peeled off the end, so each number comes out backwards.
    answer = []
    for x in nums:
        while x > 0:
            answer.append(x % 10)
            x //= 10
    return answer
