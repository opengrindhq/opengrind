def maximize_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    answer = []
    for x, limit in queries:
        best = -1
        for v in nums:
            if v <= limit:
                best = max(best, v ^ x)
        answer.append(best)
    return answer
