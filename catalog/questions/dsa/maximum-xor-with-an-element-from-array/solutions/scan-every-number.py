def maximize_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    answer = []
    for x, limit in queries:
        best = -1
        for v in nums:
            if v <= limit:
                result = v ^ x
                best = max(best, result)
        answer.append(best)
    return answer
