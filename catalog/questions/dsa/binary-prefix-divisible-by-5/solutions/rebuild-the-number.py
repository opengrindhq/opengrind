def prefixes_div_by5(nums: list[int]) -> list[bool]:
    answer = []
    for i in range(len(nums)):
        value = int("".join(str(bit) for bit in nums[: i + 1]), 2)
        answer.append(value % 5 == 0)
    return answer
