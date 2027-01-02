def xor_of_duplicates(nums):
    answer = 0
    for x in nums:
        answer ^= x
    return answer
