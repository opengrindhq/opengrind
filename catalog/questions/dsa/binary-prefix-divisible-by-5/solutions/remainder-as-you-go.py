def prefixes_div_by5(nums: list[int]) -> list[bool]:
    answer = []
    remainder = 0
    for bit in nums:
        total = remainder * 2 + bit
        remainder = total % 5
        answer.append(remainder == 0)
    return answer
