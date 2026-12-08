def xor_of_duplicates(nums: list[int]) -> int:
    seen = set()
    answer = 0
    for x in nums:
        if x in seen:
            answer ^= x
        else:
            seen.add(x)
    return answer
