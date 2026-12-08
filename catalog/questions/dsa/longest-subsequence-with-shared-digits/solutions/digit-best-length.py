def longest_shared_digits(nums: list[int]) -> int:
    best_ending = [0] * 10
    answer = 0
    for x in nums:
        digits = [int(c) for c in str(x)]
        length = 1 + max(best_ending[d] for d in digits)
        for d in digits:
            best_ending[d] = max(best_ending[d], length)
        answer = max(answer, length)
    return answer
