def get_maximum_xor(nums, maximum_bit):
    limit = 1 << maximum_bit
    current = 0
    for x in nums:
        current ^= x
    answers = []
    for i in range(len(nums)):
        best = max(range(limit), key=lambda k: current ^ k)
        answers.append(best)
        current ^= nums[len(nums) - 1 - i]
    return answers
