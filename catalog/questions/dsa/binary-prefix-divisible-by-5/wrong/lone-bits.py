def prefixes_div_by5(nums: list[int]) -> list[bool]:
    # Wrong on purpose: looks only at the newest bit, as if each prefix were a single bit.
    answer = []
    for i in range(len(nums)):
        bit = nums[i]
        says = bit == 0
        answer.append(says)
    return answer
