def prefixes_div_by5(nums: list[int]) -> list[bool]:
    answer = []
    remainder = 0
    for bit in nums:
        remainder = (remainder * 2 + bit) % 5
        answer.append(remainder == 0)
    return answer
