def get_maximum_xor(nums, maximum_bit):
    # Wrong on purpose: the mask stops at the top bit of the largest number, ignoring maximum_bit.
    mask = (1 << max(nums).bit_length()) - 1
    current = 0
    for x in nums:
        current ^= x
    answers = []
    for x in reversed(nums):
        best = current ^ mask
        answers.append(best)
        current ^= x
    return answers
