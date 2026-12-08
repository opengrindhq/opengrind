def single_number(nums: list[int]) -> int:
    answer = 0
    for bit in range(32):
        ones = 0
        for x in nums:
            ones += (x >> bit) & 1
        if ones % 3:
            answer |= 1 << bit
    # Python ints are unbounded, so turn the 32-bit pattern back into a signed value.
    if answer >= 1 << 31:
        answer -= 1 << 32
    return answer
