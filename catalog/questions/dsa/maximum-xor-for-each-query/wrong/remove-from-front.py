def get_maximum_xor(nums, maximum_bit):
    # Wrong on purpose: each round removes the first number instead of the last.
    mask = (1 << maximum_bit) - 1
    current = 0
    for x in nums:
        current ^= x
    answers = []
    for x in nums:
        best = current ^ mask
        answers.append(best)
        current ^= x
    return answers
