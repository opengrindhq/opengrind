def longest_shared_digits(nums: list[int]) -> int:
    # Wrong on purpose: links two numbers only when they end in the same digit.
    best_ending = [0] * 10
    answer = 0
    for x in nums:
        d = x % 10
        length = best_ending[d] + 1
        best_ending[d] = length
        answer = max(answer, length)
    return answer
