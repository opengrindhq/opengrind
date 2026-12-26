def separate_digits(nums: list[int]) -> list[int]:
    answer = []
    for x in nums:
        text = str(x)
        for c in text:
            answer.append(int(c))
    return answer
