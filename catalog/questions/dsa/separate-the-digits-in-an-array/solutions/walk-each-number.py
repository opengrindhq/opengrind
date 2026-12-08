def separate_digits(nums: list[int]) -> list[int]:
    answer = []
    for x in nums:
        answer.extend(int(c) for c in str(x))
    return answer
