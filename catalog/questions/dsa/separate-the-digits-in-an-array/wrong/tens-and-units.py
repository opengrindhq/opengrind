def separate_digits(nums: list[int]) -> list[int]:
    # Wrong on purpose: a number of ten or more is cut only once, into its tens and its units.
    answer = []
    for x in nums:
        if x < 10:
            answer.append(x)
        else:
            tens = x // 10
            units = x % 10
            answer.append(tens)
            answer.append(units)
    return answer
