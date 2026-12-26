def longest_shared_digits(nums: list[int]) -> int:
    # best_ending[d]: the longest chain so far that ends in a number containing the digit d.
    best_ending = [0] * 10
    answer = 0
    for x in nums:
        digits = [int(c) for c in str(x)]
        # Read every slot of x before writing any, so x never follows itself.
        before = max(best_ending[d] for d in digits)
        length = before + 1
        for d in digits:
            best_ending[d] = max(best_ending[d], length)
        answer = max(answer, length)
    return answer
