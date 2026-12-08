def prefixes_div_by5(nums: list[int]) -> list[bool]:
    # Wrong on purpose: keeps only the low 32 bits of the value, as a fixed-width integer would.
    value = 0
    answer = []
    for bit in nums:
        value = ((value << 1) | bit) & 0xFFFFFFFF
        answer.append(value % 5 == 0)
    return answer
