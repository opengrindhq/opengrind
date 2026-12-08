def xor_of_duplicates(nums: list[int]) -> int:
    # Wrong on purpose: XORs every distinct number, so the numbers that appear once are included too.
    answer = 0
    for x in set(nums):
        answer ^= x
    return answer
