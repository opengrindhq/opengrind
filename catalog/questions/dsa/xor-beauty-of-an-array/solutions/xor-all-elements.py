def xor_beauty(nums: list[int]) -> int:
    # Triples that set a bit come in odd or even counts exactly as the elements that set it do.
    answer = 0
    for x in nums:
        answer ^= x
    return answer
