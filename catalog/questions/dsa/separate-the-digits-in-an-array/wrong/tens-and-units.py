def separate_digits(nums: list[int]) -> list[int]:
    # Wrong on purpose: a number of ten or more is split once, into its tens and its units.
    answer = []
    for x in nums:
        if x < 10:
            answer.append(x)
        else:
            answer.append(x // 10)
            answer.append(x % 10)
    return answer
