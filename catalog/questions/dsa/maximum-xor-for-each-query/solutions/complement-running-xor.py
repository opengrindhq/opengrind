def get_maximum_xor(nums, maximum_bit):
    mask = (1 << maximum_bit) - 1
    current = 0
    for x in nums:
        current ^= x
    answers = []
    for x in reversed(nums):
        answers.append(current ^ mask)
        current ^= x
    return answers
