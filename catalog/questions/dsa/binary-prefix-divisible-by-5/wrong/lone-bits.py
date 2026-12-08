def prefixes_div_by5(nums: list[int]) -> list[bool]:
    # Wrong on purpose: looks only at the newest bit, as if each prefix were a single bit.
    return [bit == 0 for bit in nums]
