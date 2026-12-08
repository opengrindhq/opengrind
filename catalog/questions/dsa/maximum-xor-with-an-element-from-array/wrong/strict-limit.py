def maximize_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    answer = []
    for x, limit in queries:
        best = -1
        for v in nums:
            # Wrong on purpose: a number equal to the limit is not allowed in.
            if v < limit:
                best = max(best, v ^ x)
        answer.append(best)
    return answer
