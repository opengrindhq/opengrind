def longest_shared_digits(nums: list[int]) -> int:
    # Wrong on purpose: only chains numbers that end in the same digit.
    best = [0] * 10
    answer = 0
    for x in nums:
        d = x % 10
        length = best[d] + 1
        best[d] = length
        answer = max(answer, length)
    return answer
