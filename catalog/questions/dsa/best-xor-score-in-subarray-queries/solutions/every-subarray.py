def maximum_subarray_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    answer = []
    for lo, hi in queries:
        best = 0
        for start in range(lo, hi + 1):
            scores = []  # the score of every subarray that begins at start
            for end in range(start, hi + 1):
                # Apply the rounds literally to this subarray until one number is left.
                values = nums[start:end + 1]
                while len(values) > 1:
                    values = [a ^ b for a, b in zip(values, values[1:])]
                scores.append(values[0])
            best = max(best, max(scores))
        answer.append(best)
    return answer
